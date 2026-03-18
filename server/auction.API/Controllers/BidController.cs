using Microsoft.AspNetCore.Mvc;
using Auction.Service.Services;
using Core.Entities;

namespace auction.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BidController : ControllerBase
    {
        private readonly IBidService _bidService;

        public BidController(IBidService bidService)
        {
            _bidService = bidService;
        }

        // Create a new bid
        [HttpPost]
        public IActionResult CreateBid([FromBody] Bid bid)
        {
            if (bid == null)
            {
                return BadRequest("Bid cannot be null.");
            }

            _bidService.CreateBid(bid);
            return CreatedAtAction(nameof(CreateBid), new { id = bid.Id }, bid);
        }
    }
}