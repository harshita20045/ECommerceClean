using EcommerceClean.Domain.Entities;

namespace EcommerceClean.Application.Interfaces
{
    public interface IUserRepository
    {

        IEnumerable<User> GetAll();
        User GetById(int id);
        User Create(User user);
    }
}


