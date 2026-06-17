using EcommerceClean.Domain.Entities;

namespace EcommerceClean.Application.Interfaces
{
    public interface IUserService
    {
        IEnumerable<User> GetAll();
        User GetById(int id);
        User Register(User user);
    }
}
