using Microsoft.AspNetCore.Mvc;
using Core.Interfaces.Services;
using Core.Entities;

namespace auction.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuctionController : ControllerBase
    {
        private readonly IAuctionService _auctionService;

        public AuctionController(IAuctionService auctionService)
        {
            _auctionService = auctionService;
        }

        // Endpoint להחזרת כל המכרזים
        [HttpGet]
        public IActionResult GetAllAuctions()
        {
            var auctions = _auctionService.GetAllAuctions();
            return Ok(auctions);
        }

        // Endpoint להחזרת מכרז לפי ID
        [HttpGet("{id}")]
        public IActionResult GetAuctionById(int id)
        {
            var auction = _auctionService.GetAuctionById(id);
            if (auction == null)
                return NotFound();
            return Ok(auction);
        }

        // Endpoint להגיש הצעה למכרז
        [HttpPost("place-bid")]
        public IActionResult PlaceBid([FromBody] PlaceBidDto placeBidDto)
        {
            try
            {
                _auctionService.PlaceBid(placeBidDto.AuctionId, placeBidDto.UserId, placeBidDto.Amount);
                return Ok("Bid placed successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}