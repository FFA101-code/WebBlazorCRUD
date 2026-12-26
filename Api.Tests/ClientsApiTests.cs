using System.Net;
using System.Net.Http.Json;
using Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Api.Tests;

public sealed class ClientsApiTests : IAsyncLifetime
{
    private ApiHost _api = null!;

    public async Task InitializeAsync() => _api = await ApiHost.StartAsync();
    public async Task DisposeAsync() => await _api.DisposeAsync();

    private static ClientDto Dto(string email, string firstName = "Ada", string phone = "+49 3731 1234") => new()
    {
        FirstName = firstName,
        LastName = "Example",
        Email = email,
        Phone = phone,
        Address = "Main Street 1",
        status = "Active"
    };

    private async Task<Clients> CreateAsync(string email, string firstName = "Ada")
    {
        var response = await _api.Client.PostAsJsonAsync("/api/clients", Dto(email, firstName));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Clients>())!;
    }

    private int Count() => _api.Query(db => db.Clients.Count());

    [Fact]
    public async Task List_is_empty_at_first()
    {
        Assert.Empty((await _api.Client.GetFromJsonAsync<List<Clients>>("/api/clients"))!);
    }

    [Fact]
    public async Task List_returns_the_newest_client_first()
    {
        await CreateAsync("first@example.com");
        await CreateAsync("second@example.com");

        var clients = await _api.Client.GetFromJsonAsync<List<Clients>>("/api/clients");

        Assert.Equal(["second@example.com", "first@example.com"], clients!.Select(c => c.Email));
    }

    [Fact]
    public async Task Create_stores_every_field_and_sets_the_created_date()
    {
        var before = DateTime.Now;
        var created = await CreateAsync("ada@example.com");

        var stored = _api.Query(db => db.Clients.AsNoTracking().Single());

        Assert.Equal(created.Id, stored.Id);
        Assert.Equal(("Ada", "Example", "ada@example.com"), (stored.FirstName, stored.LastName, stored.Email));
        Assert.Equal(("+49 3731 1234", "Main Street 1", "Active"), (stored.Phone, stored.Address, stored.status));
        Assert.InRange(stored.CreatedAt, before, DateTime.Now);
    }

    [Fact]
    public async Task Create_ignores_a_created_date_sent_by_the_caller()
    {
        var dto = Dto("ada@example.com");
        dto.CreatedAt = new DateTime(2001, 1, 1);

        (await _api.Client.PostAsJsonAsync("/api/clients", dto)).EnsureSuccessStatusCode();

        Assert.NotEqual(2001, _api.Query(db => db.Clients.Single().CreatedAt.Year));
    }

    [Fact]
    public async Task Create_rejects_an_email_that_is_already_used()
    {
        await CreateAsync("ada@example.com");

        var response = await _api.Client.PostAsJsonAsync("/api/clients", Dto("ada@example.com", "Someone"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("The email address is already used", problem!.Errors["Email"]);
        Assert.Equal(1, Count());
    }

    [Fact]
    public async Task Create_rejects_an_invalid_phone_number()
    {
        var response = await _api.Client.PostAsJsonAsync("/api/clients", Dto("ada@example.com", phone: "not a phone"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Phone", problem!.Errors.Keys);
        Assert.Equal(0, Count());
    }

    [Fact]
    public async Task Create_rejects_a_client_without_a_name()
    {
        var response = await _api.Client.PostAsJsonAsync("/api/clients",
            new { lastName = "Example", email = "ada@example.com", address = "Main Street 1" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, Count());
    }

    [Fact]
    public async Task Get_returns_one_client()
    {
        var created = await CreateAsync("ada@example.com");

        var client = await _api.Client.GetFromJsonAsync<Clients>($"/api/clients/{created.Id}");

        Assert.Equal("ada@example.com", client!.Email);
    }

    [Fact]
    public async Task Update_changes_the_client_but_keeps_its_created_date()
    {
        var created = await CreateAsync("ada@example.com");

        var response = await _api.Client.PutAsJsonAsync($"/api/clients/{created.Id}", Dto("new@example.com", "Grace"));

        response.EnsureSuccessStatusCode();
        var stored = _api.Query(db => db.Clients.AsNoTracking().Single());
        Assert.Equal(("Grace", "new@example.com"), (stored.FirstName, stored.Email));
        Assert.Equal(created.CreatedAt, stored.CreatedAt);
    }

    [Fact]
    public async Task Update_can_keep_the_clients_own_email()
    {
        var created = await CreateAsync("ada@example.com");

        var response = await _api.Client.PutAsJsonAsync($"/api/clients/{created.Id}", Dto("ada@example.com", "Grace"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Update_rejects_an_email_that_belongs_to_another_client()
    {
        await CreateAsync("ada@example.com");
        var second = await CreateAsync("grace@example.com");

        var response = await _api.Client.PutAsJsonAsync($"/api/clients/{second.Id}", Dto("ada@example.com"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("grace@example.com", _api.Query(db => db.Clients.Find(second.Id)!.Email));
    }

    [Fact]
    public async Task Delete_removes_only_that_client()
    {
        var first = await CreateAsync("ada@example.com");
        await CreateAsync("grace@example.com");

        var response = await _api.Client.DeleteAsync($"/api/clients/{first.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal("grace@example.com", _api.Query(db => db.Clients.Single().Email));
    }

    [Fact]
    public async Task Unknown_ids_return_not_found()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _api.Client.GetAsync("/api/clients/99")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _api.Client.PutAsJsonAsync("/api/clients/99", Dto("a@example.com"))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _api.Client.DeleteAsync("/api/clients/99")).StatusCode);
    }

    [Fact]
    public async Task The_database_itself_refuses_a_duplicate_email()
    {
        await CreateAsync("ada@example.com");

        Assert.Throws<DbUpdateException>(() => _api.Query(db =>
        {
            db.Clients.Add(new Clients { FirstName = "B", LastName = "B", Email = "ada@example.com", Address = "B" });
            return db.SaveChanges();
        }));
    }
}
