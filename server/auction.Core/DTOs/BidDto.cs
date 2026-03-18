namespace Core.DTOs
{
    public class BidDto
    {
        public int UserId { get; set; }

        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}