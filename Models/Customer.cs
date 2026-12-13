// Enforce email uniqueness at the database level.
// Prevent duplicate email addresses even when multiple
// requests attempt to insert or update records simultaneously.
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace MVC_Basic_2.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class Customer
    {
        public int Id { get; set; }

        // Customer name is mandatory.
        [Required]
        public string Name { get; set; } = "";

        // Validate that the email address is provided
        // and has a valid email format.
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        public string City { get; set; } = "";
    }
}
