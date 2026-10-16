using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POKER
{
    
    internal class Hand
    {
        List<Card> playerHand=new List<Card>();
        public HandRank Rank {  get; set; }
        public void addCard(Card cardDrawn)
        {
            playerHand.Add(cardDrawn);
        }
        public List<Card> getHand()
        {
            return playerHand;
        }
        public HandRank getHandRank()
        {
            return Rank;
        }
    }
}
