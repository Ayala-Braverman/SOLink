public class AuctionRepository : IAuctionRepository
{
    private readonly AppDbContext _context;

    public AuctionRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Auction> GetAll()
    {
        return _context.Auctions.ToList();
    }

    public Auction GetById(int id)
    {
        return _context.Auctions
            .Include(a => a.Bids)
            .FirstOrDefault(a => a.Id == id);
    }

    public void Add(Auction auction)
    {
        _context.Auctions.Add(auction);
    }

    public void Update(Auction auction)
    {
        _context.Auctions.Update(auction);
    }
}