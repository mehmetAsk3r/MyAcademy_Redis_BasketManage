using RedisBasketApp.Web.Entities.Common;

namespace RedisBasketApp.Web.Entities.Product
{
    public class Product: BaseEntity
    { 
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
    }
}
