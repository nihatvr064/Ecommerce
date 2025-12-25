using Market.DataAccessLayer.DataContext;
using Market.DataAccessLayer.Models;
using Market.DataAccessLayer.Repositories.Contracts;

namespace Market.DataAccessLayer.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private static readonly MarketDataBase _database = new MarketDataBase();
        public void Add(Product entity)
        {
            MarketDataBase.Products.Add(entity);
        }

        public void Delete(int id)
        {
            var product = GetById(id);
            if (product is not null)
            {
                MarketDataBase.Products.Remove(product);
                return;
            }
            throw new Exception("Product Not Found");
        }

        public Product? GetById(int id)
        {
            var product = MarketDataBase.Products.SingleOrDefault(p => p.Id == id);
            return product;
        }

        public List<Product> GetAll()
        {
            return MarketDataBase.Products;
        }


        public void Update(int id, Product product)
        {

            var existingProduct = GetById(id);
            if (existingProduct is not null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Category = product.Category;
                return;
            }
            throw new Exception("Product Not Found");
        }
    }
}