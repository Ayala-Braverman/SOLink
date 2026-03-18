namespace Core.DTOs
{
    public class PlaceBidDto
    {
        public int AuctionId { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; }
    }
}