using System;
using Microsoft.AspNetCore.Identity;

namespace UserRoles.Models
{
    public class Users : IdentityUser
    {
        public string? FullName { get; set; }

        public string? Address { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string? ProfilePicture { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}