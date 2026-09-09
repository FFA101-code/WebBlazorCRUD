using Api.Model;
using Api.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public ClientsController(ApplicationDbContext context)
        {
            this.context = context;
        }
        [HttpGet]
        public List<Clients> GetClients()
        {
            return context.Clients.OrderByDescending(c => c.Id).ToList();

        }
        [HttpGet("{id}")]
        public IActionResult GetClient(int id)
        {
            var client = context.Clients.FirstOrDefault(c => c.Id == id);
            if (client == null)
            {
                return NotFound();
            }
            return Ok(client);
        }

        [HttpPost]
        public IActionResult CreateClient(ClientDto clientDto)
        {
            var otherClient = context.Clients
                .FirstOrDefault(c => c.Email == clientDto.Email);

            if (otherClient != null)
            {
                ModelState.AddModelError("Email", "The email address is already used");

                var validation = new ValidationProblemDetails(ModelState);

                return BadRequest(validation);
            }

            var client = new Clients
            {
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                Email = clientDto.Email,
                Phone = clientDto.Phone,
                Address = clientDto.Address,
                status = clientDto.status,
                CreatedAt = DateTime.Now
            };

            context.Clients.Add(client);
            context.SaveChanges();

            return Ok(client);
        }
        [HttpPut("{id}")]
        public IActionResult EditClient(int id, ClientDto clientDto)
        {
            // Check if another client already uses this email
            var otherClient = context.Clients
                .FirstOrDefault(c => c.Id != id && c.Email == clientDto.Email);

            if (otherClient != null)
            {
                ModelState.AddModelError("Email", "The email address is already used");

                var validation = new ValidationProblemDetails(ModelState);

                return BadRequest(validation);
            }

            // Find client by Id
            var client = context.Clients.Find(id);

            if (client == null)
            {
                return NotFound();
            }

            // Update client information
            client.FirstName = clientDto.FirstName;
            client.LastName = clientDto.LastName;
            client.Email = clientDto.Email;
            client.Phone = clientDto.Phone;
            client.Address = clientDto.Address;
            client.status = clientDto.status;

            // Save changes
            context.SaveChanges();

            return Ok(client);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteClient(int id)
        {
            var client = context.Clients.Find(id);

            if (client == null)
            {
                return NotFound();
            }

            context.Clients.Remove(client);
            context.SaveChanges();

            return NoContent();
        }

    }
}

