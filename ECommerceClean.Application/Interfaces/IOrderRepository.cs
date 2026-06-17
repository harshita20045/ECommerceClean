using EcommerceClean.Domain.Entities;

namespace EcommerceClean.Application.Interfaces
{
    public interface IOrderRepository
    {
        void Create(Order order);
        IEnumerable<Order> GetByUserId(int userId);
    }
}
