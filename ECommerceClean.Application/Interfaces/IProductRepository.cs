using EcommerceClean.Domain.Entities;

namespace EcommerceClean.Application.Interfaces;

public interface IProductRepository
{
    IEnumerable<Product> GetAllProducts();
    Product GetById(int id);
    Product Create(Product product);
}
