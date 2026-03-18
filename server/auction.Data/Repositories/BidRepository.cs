public class BidRepository : IBidRepository
{
    private readonly AppDbContext _context;

    public BidRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Add(Bid bid)
    {
        _context.Bids.Add(bid);
    }

    public List<Bid> GetByAuctionId(int auctionId)
    {
        return _context.Bids
            .Where(b => b.AuctionId == auctionId)
            .ToList();
    }
}