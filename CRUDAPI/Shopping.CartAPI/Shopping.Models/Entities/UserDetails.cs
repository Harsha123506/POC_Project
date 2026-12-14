using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Models.Entities
{
    public class UserDetails
    {
        public int Id { get; set; }
        public string? userName { get; set; }
        public string? Email { get; set; }
        public byte[]? PasswordHash { get; set; }
        public byte[]? PasswordSalt { get; set; }
        public string? PhoneNumber { get; set; }
        public bool isAdmin { get; set; }

    }
}
