using EcommerceClean.Domain.Entities;

namespace EcommerceClean.Application.Interfaces
{
    public interface IOrderService
    {
        void CreateOrder(Order request);
        IEnumerable<Order> GetUserOrders(int userId);
    }
}
