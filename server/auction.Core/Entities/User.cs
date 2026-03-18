using Core.Entities;
using Microsoft.EntityFrameworkCore;
namespace Core.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public List<Bid> Bids { get; set; } = new();
    }
}