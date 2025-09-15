using Microsoft.AspNetCore.Identity;

namespace POL_App.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; } = "";
        public string Pno { get; set; } = "";
        public string Designation { get; set; } = "";
        public string Department { get; set; } = "";
    }
}
