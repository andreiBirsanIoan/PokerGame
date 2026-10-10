using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POKER
{
    enum HandRank
    {
        HighCard=0,
        OnePair=1,
        TwoPair=2,
        ThreeOfAKind=3,
        Straight=4,
        Flush=5,
        FullHouse=6,
        FourOfAKind=7,
        StraightFlush=8,
        RoyalFlush=9
             
    };
    internal class Hand
    {
        List<Card> playerHand;
        public HandRank Rank {  get; set; }
        public Hand()
        {
            playerHand = new List<Card>();
        }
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
