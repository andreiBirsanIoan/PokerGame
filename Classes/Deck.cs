using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace POKER
{
    internal class Deck
    {
        List<Card> cards;
        int cardsNumber;
        bool isDrawn = false;
        Random rnd = new Random();
        public Deck()
        {
            cardsNumber = 52;
            cards = new List<Card>();
            for(int cardSuits = 0; cardSuits < 4; cardSuits++)
            {
                Suit cardSuit = (Suit)cardSuits;
                for(int cardValue = 0; cardValue < 13; cardValue++)
                {
                    cards.Add(new Card(cardSuit, (Value)cardValue));
                }
            }
            ShuffleDeck();
        }
        public Card DrawCard()
        {
            if (cards.Count>0)
            {
                Card firstCard = cards[0];
                cards.Remove(cards[0]);
                return firstCard;
            }
            else
            {
                throw new Exception("DECK EMPTY");
            }
        }
        public void ShuffleDeck()
        {
            
            for (int i = cards.Count-1; i >=1; i--)
            {
                Card cr = cards[i];
                int j = rnd.Next(i+1);
                Card temp = cards[i];
                cards[i] = cards[j];
                cards[j] = temp;

            }
        }
    }
}
