using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POKER
{
    internal class Player
    {
        int[] frequency; //vector de frecventa pentru fiecare valoare care apare, de la 2(valoarea 0) la as(valoarea 13)
        Hand playerHand;

        public int Money { get; set; }
        public String Name { get; set; }
        public Player(string name,int money)
        {
            playerHand = new Hand();
            Money = money; 
            Name = name;
        }
        public void fillHand(Deck deck)
        {
            while (playerHand.getHand().Count < 2)
            {
                playerHand.addCard(deck.drawCard()); 
            }
        }
        public void AddCard(Card c)
        {
            playerHand.addCard(c);
            
        }
        public Hand getPlayerHand()
        {
            return playerHand;
        }
        public void checkForPair(Hand playerHand)
        {
            frequency = new int[13];
            int noPairs = 0;
            foreach (Card c in playerHand.getHand())
            {
                frequency[(int)c.cardValue]++; //convertesc value in int pentru ca este default de tip value 
            }
           for(int i = 0; i < 13; i++)
            {
                if (frequency[i] == 2)
                {
                    noPairs++;
                }
            }
            switch (noPairs) //verific nr de perechi si in functie de aia stabilesc ce mana are jucatorul
            {
                case 1:
                    {
                        playerHand.Rank = HandRank.OnePair;
                            break;
                    }
                case 2:
                    {
                        playerHand.Rank = HandRank.TwoPair;
                        break;
                    }
                default:
                    {
                        playerHand.Rank=HandRank.HighCard;
                        break;
                    }
            }
            
        }
        public void checkForThreeOfAKind(Hand playerHand)
        {
            bool hasThreeOfAKind = false;
            frequency = new int[13];
            foreach(Card c in playerHand.getHand())
            {
                frequency[(int)c.cardValue]++;
            }
            for(int i = 0; i < 13; i++)
            {
                if(frequency[i] == 3)
                {
                    playerHand.Rank = HandRank.ThreeOfAKind;
                    hasThreeOfAKind = true;
                }
            }
            if (!hasThreeOfAKind)
            {
                playerHand.Rank= HandRank.HighCard;
            }

        }
        public void checkForStraight(Hand playerHand)
        {
            frequency = new int[13];
            bool fiveInARow = true;
            bool hasStraight = false;
            foreach (Card c in playerHand.getHand())
            {
                frequency[(int)c.cardValue]++;
            }
            for (int i = 0; i < 8; i++)
            {
                fiveInARow = true;
                for (int j = i; j < i + 5; j++)
                {
                    if (frequency[j] == 0)
                    {
                        fiveInARow = false;
                    }

                }
                if (fiveInARow)
                {
                    hasStraight = true;
                    playerHand.Rank = HandRank.Straight;
                }
            }
        }
        

    }
}
