using Core.Entities;

namespace Core.Interfaces.Repositories
{
    public interface IAuctionRepository
    {
        List<Auction> GetAll();
        Auction GetById(int id);

        void Add(Auction auction);
        void Update(Auction auction);
    }
}