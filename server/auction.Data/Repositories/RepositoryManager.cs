using Core.Interfaces.Repositories;
using Data.Context;

namespace Data.Repositories
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly AppDbContext _context;

        public IAuctionRepository Auctions { get; }
        public IBidRepository Bids { get; }
        public IUserRepository Users { get; }

        public RepositoryManager(
            AppDbContext context,
            IAuctionRepository auctionRepository,
            IBidRepository bidRepository,
            IUserRepository userRepository)
        {
            _context = context;
            Auctions = auctionRepository;
            Bids = bidRepository;
            Users = userRepository;
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}