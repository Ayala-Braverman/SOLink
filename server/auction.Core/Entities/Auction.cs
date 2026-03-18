using Core.Entities;  
using Core.Enums;
using Microsoft.EntityFrameworkCore;  
namespace Core.Entities
{
    public class Auction
{
    public int Id { get; set; }

    public string Title { get; set; }

    public decimal CurrentPrice { get; set; }

    public DateTime EndTime { get; set; }

    public AuctionStatus Status { get; set; }

    public List<Bid> Bids { get; set; }

    public byte[] RowVersion { get; set; }
}
}
