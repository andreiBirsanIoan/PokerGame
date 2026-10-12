using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POKER
{
    internal class HandEvaluator
    {
        private int[] valueFrequency; //vector de frecventa pentru fiecare valoare care apare, de la 2(valoarea 0) la as(valoarea 13)
        private int[] colorFrequency;
        public List<Player> decideOnWinner(List<Player> player)
        {
            List<Player> Winners=new List<Player>();
            foreach(Player p in player)
            {
                Hand best5CardHand = getBestHand(p.getPlayerHand());
                p.getPlayerHand().Rank = best5CardHand.Rank;
                p.setPlayerHand(best5CardHand);
                string textCarti = "";
                foreach (Card c in best5CardHand.getHand())
                {
                    textCarti += c.ToString() + ", ";
                }
                Console.WriteLine(textCarti);
                Console.WriteLine($"{p.Name} are rangul: {p.getPlayerHand().Rank}");
            }
            int maxHand = -1;
            foreach (Player p in player)
            {
                int currentRank = (int)p.getPlayerHand().Rank;
                if (currentRank > maxHand)
                {
                    maxHand = currentRank;
                }
            }
            foreach (Player p in player)
            {
                if ((int)p.getPlayerHand().Rank == maxHand)
                {
                    Winners.Add(p);
                }
            }

            // Afișăm câștigătorii în consolă
            Console.WriteLine("\n=== CASTIGATORI ===");
            foreach (Player w in Winners)
            {
                Console.WriteLine($"Castigator: {w.Name} cu {w.getPlayerHand().Rank}!");
            }

            return Winners;
        }
        public Hand getBestHand(Hand hand)
        {
            Hand bestHand = null;
            for (int i = 0; i < 7; i++)
            {
                for (int j = i + 1; j < 7; j++)
                {
                    Hand currentHand = new Hand();
                    List<Card> playerCards = hand.getHand();
                    for (int k = 0; k < 7; k++)
                    {
                        if (k != i && k != j)
                        {
                            currentHand.addCard(playerCards[k]);
                        }
                    }
                    evalauteHand(currentHand);
                    if (bestHand == null || (int)currentHand.Rank > (int)bestHand.Rank)
                    {
                        bestHand = currentHand;
                    }
                }
            }
            return bestHand;
        }
        private void evalauteHand(Hand hand)
        {
            //verific toate combinatiile in ordine descrescatoare pentru a vedea cea mai buna mana posibila
            if (checkForRoyalFlush(hand)) return;
            if (checkForStraightFlush(hand)) return;
            if (check4FourOfAKind(hand)) return;
            if (checkForFullHouse(hand)) return;
            if (checkForFlush(hand)) return;
            if (checkForStraight(hand)) return;
            if (checkForThreeOfAKind(hand)) return;
            if (checkForPair(hand)) return;

            // Dacă nu a picat pe nimic, este High Card
            hand.Rank = HandRank.HighCard;
        }
        public bool checkForPair(Hand playerHand)
        {
            valueFrequency = new int[13];
            int noPairs = 0;
            foreach (Card c in playerHand.getHand())
            {
                valueFrequency[(int)c.cardValue]++; //convertesc value in int pentru ca este default de tip value 
            }
            for (int i = 0; i < 13; i++)
            {
                if (valueFrequency[i] == 2)
                {
                    noPairs++;
                }
            }
            switch (noPairs) //verific nr de perechi si in functie de aia stabilesc ce mana are jucatorul
            {
                case 1:

                    playerHand.Rank = HandRank.OnePair;
                    return true;


                case 2:

                    playerHand.Rank = HandRank.TwoPair;
                    return true;

                default:

                    return false;

            }

        }
        public bool checkForThreeOfAKind(Hand playerHand)
        {
            valueFrequency = new int[13];
            foreach (Card c in playerHand.getHand())
            {
                valueFrequency[(int)c.cardValue]++;
            }
            for (int i = 0; i < 13; i++)
            {
                if (valueFrequency[i] == 3)
                {
                    playerHand.Rank = HandRank.ThreeOfAKind;
                    return true;
                }
            }
            return false;

        }
        public bool checkForStraight(Hand playerHand)
        {
            valueFrequency = new int[13];
            bool fiveInARow = true;

            foreach (Card c in playerHand.getHand())
            {
                valueFrequency[(int)c.cardValue]++;
            }
            for (int i = 0; i < 8; i++)
            {
                fiveInARow = true;
                for (int j = i; j < i + 5; j++)
                {
                    if (valueFrequency[j] == 0)
                    {
                        fiveInARow = false;
                    }

                }
                if (fiveInARow)
                {
                    playerHand.Rank = HandRank.Straight;
                    return true;
                }
            }
            return false;
        }
        public bool checkForFlush(Hand playerHand)
        {
            colorFrequency = new int[4];
            foreach (Card c in playerHand.getHand())
            {
                colorFrequency[(int)c.cardSuit]++;
            }
            for (int i = 0; i < 4; i++)
            {
                if (colorFrequency[i] >= 5)
                {
                    playerHand.Rank = HandRank.Flush;
                    return true;
                }
            }
            return false;
        }
        public bool checkForFullHouse(Hand playerHand)
        {
            valueFrequency = new int[13];

            foreach (Card card in playerHand.getHand())
            {
                valueFrequency[(int)card.cardValue]++;
            }
            for (int i = 0; i < 13; i++)
            {
                if (valueFrequency[i] == 3)
                {
                    for (int j = 0; j < 13; j++)
                    {
                        if (valueFrequency[j] >= 2 && j != i)
                        {
                            playerHand.Rank = HandRank.FullHouse;
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        public bool check4FourOfAKind(Hand playerHand)
        {
            valueFrequency = new int[13];
            foreach (Card c in playerHand.getHand())
            {
                valueFrequency[(int)c.cardValue]++;
            }
            for (int i = 0; i < 13; i++)
            {
                if (valueFrequency[i] == 4)
                {
                    playerHand.Rank = HandRank.FourOfAKind;
                    return true;
                }
            }
            return false;
        }
        public bool checkForStraightFlush(Hand playerHand)
        {
            int[] suitedCard = new int[13];
            valueFrequency = new int[13];
            colorFrequency = new int[4];
            bool fiveInARow = false;
            int j = 0;
            bool sameColor = false;
            foreach (Card c in playerHand.getHand())
            {
                colorFrequency[(int)c.cardSuit]++;
                valueFrequency[(int)c.cardValue]++;
            }
            for (int i = 0; i < 4; i++)
            {
                if (colorFrequency[i] >= 5)
                {
                    sameColor = true;
                    j = i; //retin culoarea pe care o caut ( de ce tip sunt cele 5 carti)
                }

            }
            foreach (Card c in playerHand.getHand())
            {
                if ((int)c.cardSuit == j)
                {
                    suitedCard[(int)c.cardValue]++;
                }
            }
            if (!sameColor)
            {
                return false;
            }
            for (int i = 0; i < 8; i++)
            {
                fiveInARow = true;
                for (int k = i; k < i + 5; k++)
                {
                    if (suitedCard[k] == 0)
                    {
                        fiveInARow = false;
                    }
                }
                if (fiveInARow)
                {
                    playerHand.Rank = HandRank.StraightFlush;
                    return true;
                }

            }
            return false;
        }
        public bool checkForRoyalFlush(Hand playerHand)
        {
            valueFrequency = new int[13];

            foreach (Card card in playerHand.getHand())
            {
                valueFrequency[(int)card.cardValue]++;
            }
            if (checkForStraightFlush(playerHand))
            {
                if (valueFrequency[12] > 0)
                {
                    playerHand.Rank = HandRank.RoyalFlush;
                    return true;
                }
            }
            return false;
        }
        
    }
}
