using Market.DataAccessLayer.DataContext;
using Market.DataAccessLayer.Models;
using Market.DataAccessLayer.Repositories.Contracts;

namespace Market.DataAccessLayer.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private static readonly MarketDataBase _database = new();

        public void Add(Category entity)
        {
            MarketDataBase.Categories.Add(entity);
        }

        public void Delete(int id)
        {
            var category = GetById(id);
            if (category is not null)
            {
                MarketDataBase.Categories.Remove(category);
                return;
            }
            throw new Exception("Category Not Found");
        }

        public List<Category> GetAll()
        {
            return MarketDataBase.Categories;
        }

        public Category? GetById(int id)
        {
            var category = MarketDataBase.Categories.SingleOrDefault(c => c.Id == id);
            return category;


        }

        public void Update(int id, Category entity)
        {
            var existingCategory = GetById(id);
            if (existingCategory is not null)
            {
                existingCategory.Name = entity.Name;
                existingCategory.Products = entity.Products;
            }
            else
            {
                throw new Exception("Category Not Found");
            }
                
        }
    }
}