using Microsoft.AspNetCore.Identity;

namespace Olympics.Data.Entities
{
    public class ApplicationUser:IdentityUser
    {
        public string? FirstName { get; set; } //optional field
        public string? LastName { get; set; } //optional field
    }
}
