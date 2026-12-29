using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RedisBasketApp.Web.Entities.Product;
using RedisBasketApp.Web.Entities.Users;

namespace RedisBasketApp.Web.Context
{
    public class AppDbContext(DbContextOptions options) : IdentityDbContext<AppUser, AppRole, string>(options)
    {

        public DbSet<Product> Products { get; set; }
    }


}
