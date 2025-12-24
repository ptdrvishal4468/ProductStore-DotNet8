using ProductStore.Domain;
using System.Collections.Generic;

namespace ProductStore.Application.Interfaces
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts();
        Product? GetProductById(int id); // nullable return type
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int id);
    }
}