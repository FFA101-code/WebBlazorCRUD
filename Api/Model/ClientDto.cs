using System.ComponentModel.DataAnnotations;

namespace Api.Model
{
    public class ClientDto
    {
 
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; } = string.Empty;
        [Phone]
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; }
        public string status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

    }
}
