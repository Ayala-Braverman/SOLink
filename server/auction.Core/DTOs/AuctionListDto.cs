namespace Core.DTOs
{
    public class AuctionListDto
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public decimal CurrentPrice { get; set; }

        public string Status { get; set; }

        public TimeSpan TimeLeft { get; set; }
    }
}