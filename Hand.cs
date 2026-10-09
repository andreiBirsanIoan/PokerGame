using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POKER
{
    enum HandRank
    {
        HighCard,
        OnePair,
        TwoPair,
        ThreeOfAKind,
        Straight,
        Flush,
        FullHouse,
        FourOfAKind,
        StraightFlush,
        RoyalFlush
             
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
