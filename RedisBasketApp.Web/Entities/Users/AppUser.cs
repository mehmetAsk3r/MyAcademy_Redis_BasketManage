using Microsoft.AspNetCore.Identity;

namespace RedisBasketApp.Web.Entities.Users
{
    public class AppUser: IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
