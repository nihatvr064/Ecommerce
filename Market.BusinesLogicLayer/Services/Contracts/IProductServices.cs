using Market.BusinesLogicLayer.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Market.BusinesLogicLayer.Services.Contracts
{
    public interface IProductServices
    {
        List<ProductDto> GetProducts();
        ProductDto? GetProductById(int id);
        void AddProduct(CreateProductDto createProduct);
        void UpdateProduct(int id, decimal price, UpdateProductDto uptadeProduct);
        void DeleteProduct(int id);
    }
}
