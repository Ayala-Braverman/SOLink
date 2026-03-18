namespace Core.DTOs
{
    public class AuctionDetailsDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public decimal CurrentPrice { get; set; }

        public string Status { get; set; }

        public DateTime EndTime { get; set; }

        public List<BidDto> Bids { get; set; }
    }
}