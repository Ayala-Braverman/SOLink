using Core.Entities;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;

namespace Auction.Service.Services
{
    public class BidService : IBidService
    {
        private readonly IRepositoryManager _repositoryManager;

        public BidService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        // יצירת הצעה חדשה
        public void CreateBid(Bid bid)
        {
            _repositoryManager.Bids.Add(bid);
            _repositoryManager.Save();
        }
    }
}