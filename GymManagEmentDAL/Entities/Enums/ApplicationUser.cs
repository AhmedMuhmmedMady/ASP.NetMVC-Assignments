using Microsoft.AspNetCore.Identity;

namespace GymManagementDAL.Entities.Enums
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
    }
}