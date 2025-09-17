using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class UserProfile
    {
        [Key]
        public int UserID { get; set; }
        public string? UserName { get; set; }
        public string? PasswordHash { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public string? EmailId { get; set; }
        public bool IsActive { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {MiddleName} {LastName}";
        [NotMapped]
        public List<string> Roles { get; set; } = new();

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
