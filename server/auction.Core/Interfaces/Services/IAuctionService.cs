using Core.Entities;

namespace Core.Interfaces.Services
{
    public interface IAuctionService
    {
        List<Auction> GetAllAuctions();

        Auction GetAuctionById(int id);

        void PlaceBid(int auctionId, int userId, decimal amount);
    }
}