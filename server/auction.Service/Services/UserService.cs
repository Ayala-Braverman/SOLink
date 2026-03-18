using Core.Entities;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;

namespace Auction.Service.Services
{
    public class UserService : IUserService
    {
        private readonly IRepositoryManager _repositoryManager;

        public UserService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        // השגת משתמש לפי ID
        public User GetUser(int id)
        {
            return _repositoryManager.Users.GetById(id);
        }
    }
}