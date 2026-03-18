namespace Core.Interfaces.Repositories
{
    public interface IRepositoryManager
    {
        IAuctionRepository Auctions { get; }
        IBidRepository Bids { get; }
        IUserRepository Users { get; }

        void Save();
    }
}