using EcommerceClean.Domain.Entities;

namespace EcommerceClean.Application.Interfaces;

public interface IProductService
{
    IEnumerable<Product> GetAll();
    Product GetById(int id);
    Product Create(Product product);



}
