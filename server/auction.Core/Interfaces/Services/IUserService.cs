using Core.Entities;

namespace Core.Interfaces.Services
{
    public interface IUserService
    {
        User GetUser(int id);
    }
}