
using Market.BusinesLogicLayer.Dtos;

namespace Market.BusinesLogicLayer.Services.Contracts
{
    public interface ICategoryServices
    {
        List<CategoryDto> GetCategories();
        CategoryDto GetCategoryById(int id);
        void AddCategory(CreateCategoryDto creatCategory);
        void UpdateCategory(int id, UpdateCategoryDto uptadeCategory);
        void DeleteCategory(int id);

    }
}
