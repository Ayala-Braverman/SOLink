using Core.Entities;
using Core.Interfaces.Repositories;
using Core.Interfaces.Services;
using System;
using System.Collections.Generic;

namespace Auction.Service.Services
{
    public class AuctionService : IAuctionService
    {
        private readonly IRepositoryManager _repositoryManager;

        public AuctionService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        // השגת כל המכירות
        public List<Auction> GetAllAuctions()
        {
            return _repositoryManager.Auctions.GetAll();
        }

        // השגת מכירה ספציפית לפי ID
        public Auction GetAuctionById(int id)
        {
            return _repositoryManager.Auctions.GetById(id);
        }

        // הגשת הצעה למכרז
        public void PlaceBid(int auctionId, int userId, decimal amount)
        {
            bool saved = false;

            while (!saved)
            {
                try
                {
                    var auction = _repositoryManager.Auctions.GetById(auctionId);

                    // בדוק אם המכירה סגורה
                    if (auction.Status == AuctionStatus.Closed)
                        throw new Exception("Auction closed");

                    // בדוק אם ההצעה גבוהה מספיק
                    if (amount <= auction.CurrentPrice)
                        throw new Exception("Bid too low");

                    // צור את ההצעה
                    var bid = new Bid
                    {
                        AuctionId = auctionId,
                        UserId = userId,
                        Amount = amount,
                        CreatedAt = DateTime.Now
                    };

                    // הוסף את ההצעה
                    _repositoryManager.Bids.Add(bid);

                    // עדכן את המחיר הנוכחי
                    auction.CurrentPrice = amount;

                    // עדכן את המכירה
                    _repositoryManager.Auctions.Update(auction);

                    // שמור את השינויים
                    _repositoryManager.Save();

                    saved = true;
                }
                catch (DbUpdateConcurrencyException)
                {
                    // במקרה של התנגשויות, ננסה שוב
                    // נשיג את המכרז שוב, ונעשה את אותה פעולה
                }
            }
        }
    }
}