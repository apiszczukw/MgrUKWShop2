using Microsoft.AspNetCore.Identity;

namespace MgrUKWShop2.Models.Users
{
    public class AppUser : IdentityUser<int>
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }
    }
}
