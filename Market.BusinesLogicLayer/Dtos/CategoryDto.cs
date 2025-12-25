using Market.DataAccessLayer.Models;
namespace Market.BusinesLogicLayer.Dtos
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public List<Product> Products { get; set; } = new();

    }
    public class CreateCategoryDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class UpdateCategoryDto
    {
        public string? Name { get; set; }
    }
}
