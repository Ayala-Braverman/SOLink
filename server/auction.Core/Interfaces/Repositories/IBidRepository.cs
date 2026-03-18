using Core.Entities;

namespace Core.Interfaces.Repositories
{
    public interface IBidRepository
    {
        void Add(Bid bid);

        List<Bid> GetByAuctionId(int auctionId);
    }
}