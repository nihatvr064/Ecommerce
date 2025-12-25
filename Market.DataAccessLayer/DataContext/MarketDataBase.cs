using Market.DataAccessLayer.Models;


namespace Market.DataAccessLayer.DataContext
{
    public class MarketDataBase
    {
        public static List<Product> Products { get; set; } = [];
        public static List<Category> Categories { get; set; } = [];

        public MarketDataBase()
        {
            var categoryA = new Category { Id = 1, Name = "Meyve Terevez" };
            var categoryB = new Category { Id = 2, Name = "Sud mehsullari" };

            Categories.AddRange([categoryA, categoryB]);

            var product1 = new Product { Id = 1, Name = "Alma", Price = 3.5m, Category = categoryA };
            var product2 = new Product { Id = 2, Name = "Armud", Price = 6.5m, Category = categoryA };
            var product3 = new Product { Id = 3, Name = "Qatiq", Price = 9.5m, Category = categoryB };
            var product4 = new Product { Id = 4, Name = "Pendir", Price = 17m, Category = categoryB };
            Products.AddRange([product1, product2, product3, product4]);

        }
    }
}
