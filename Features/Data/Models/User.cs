using LibraryManagement.Features.Data.Enums;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Features.Data.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(100), EmailAddress]
        public string Email { get; set; }
        [Required, MaxLength(20)]
        public string Username { get; set; }
        [Required, MaxLength(30)]
        public string Password { get; set; }
        public Role Roles { get; set; } = Role.User;
        public string PasswordHash { get; internal set; }
    }
}
