using Microsoft.EntityFrameworkCore;

namespace Api.Model
{
    [Index(nameof(Email), IsUnique = true)]
    public class Clients
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; }
        public string status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }


    }
}
