using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace POKER
{
    internal class HandEvaluator
    {
        private int[] valueFrequency; //vector de frecventa pentru fiecare valoare care apare, de la 2(valoarea 0) la as(valoarea 13)
        private int[] colorFrequency;
        
        public List<Player> DecideOnWinner(List<Player> player,int totalPot)
        {
            List<Player> Winners=new List<Player>();
            foreach(Player p in player)
            {
                Hand best5CardHand = GetBestHand(p.getPlayerHand());
                p.getPlayerHand().Rank = best5CardHand.Rank;
                p.setPlayerHand(best5CardHand);
                string textCarti = "";
                foreach (Card c in best5CardHand.GetHand())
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
                if (Winners.Count == 0)
                {
                    if ((int)p.getPlayerHand().Rank == maxHand)
                    {
                        Winners.Add(p);
                        continue; //sa nu il mai compare cu el insusi
                    }
                }
                if ((int)p.getPlayerHand().Rank == maxHand)
                {
                    int decision = DecideWinner(GetTieBreakers(p.getPlayerHand().GetHand(), p.getPlayerHand().Rank), GetTieBreakers(Winners[0].getPlayerHand().GetHand(), Winners[0].getPlayerHand().Rank));
                    if (decision == 0) 
                    {
                        Winners.Add(p);
                    }
                    else if(decision == 1)
                    {
                        Winners.Clear();
                        Winners.Add(p);
                    }
                }
            }
            sharePool(Winners, totalPot);
            // Afișăm câștigătorii în consolă
            
            Console.WriteLine("\n=== CASTIGATORI ===");
            

            return Winners;
        }
        public void sharePool(List<Player> winnerlist,int roundPot)
        {
            int numberOfWinners = winnerlist.Count;
            foreach(Player p in winnerlist)
            {
                p.Money += roundPot / numberOfWinners;
            }
        }
        public Hand GetBestHand(Hand hand)
        {
            Hand bestHand = null;
            for (int i = 0; i < 7; i++)
            {
                for (int j = i + 1; j < 7; j++)
                {
                    Hand currentHand = new Hand();
                    List<Card> playerCards = hand.GetHand();
                    for (int k = 0; k < 7; k++)
                    {
                        if (k != i && k != j)
                        {
                            currentHand.AddCard(playerCards[k]);
                        }
                    }
                    EvalauteHand(currentHand);
                    if (bestHand == null || (int)currentHand.Rank > (int)bestHand.Rank)
                    {
                        bestHand = currentHand;
                    }
                }
            }
            return bestHand;
        }
        private void EvalauteHand(Hand hand)
        {
            //verific toate combinatiile in ordine descrescatoare pentru a vedea cea mai buna mana posibila
            if (CheckForRoyalFlush(hand)) return;
            if (CheckForStraightFlush(hand)) return;
            if (Check4FourOfAKind(hand)) return;
            if (CheckForFullHouse(hand)) return;
            if (CheckForFlush(hand)) return;
            if (CheckForStraight(hand)) return;
            if (CheckForThreeOfAKind(hand)) return;
            if (CheckForPair(hand)) return;

            // Dacă nu a picat pe nimic, este High Card
            hand.Rank = HandRank.HighCard;
        }
        public bool CheckForPair(Hand playerHand)
        {
            valueFrequency = new int[13];
            int noPairs = 0;
            foreach (Card c in playerHand.GetHand())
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
        public bool CheckForThreeOfAKind(Hand playerHand)
        {
            valueFrequency = new int[13];
            foreach (Card c in playerHand.GetHand())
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
        public bool CheckForStraight(Hand playerHand)
        {
            valueFrequency = new int[13];
            bool fiveInARow = true;

            foreach (Card c in playerHand.GetHand())
            {
                valueFrequency[(int)c.cardValue]++;
            }
            if (valueFrequency[12] == 1)
            {

                for (int i = 0; i < 4; i++)
                {
                    if (valueFrequency[i] == 0)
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

            for (int i = 0; i < 9; i++)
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
        public bool CheckForFlush(Hand playerHand)
        {
            colorFrequency = new int[4];
            foreach (Card c in playerHand.GetHand())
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
        public bool CheckForFullHouse(Hand playerHand)
        {
            valueFrequency = new int[13];

            foreach (Card card in playerHand.GetHand())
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
        public bool Check4FourOfAKind(Hand playerHand)
        {
            valueFrequency = new int[13];
            foreach (Card c in playerHand.GetHand())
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
        public bool CheckForStraightFlush(Hand playerHand)
        {
            int[] suitedCard = new int[13];
            valueFrequency = new int[13];
            colorFrequency = new int[4];
            bool fiveInARow = false;
            int j = 0;
            bool sameColor = false;
            foreach (Card c in playerHand.GetHand())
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
            foreach (Card c in playerHand.GetHand())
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
        public bool CheckForRoyalFlush(Hand playerHand)
        {
            valueFrequency = new int[13];

            foreach (Card card in playerHand.GetHand())
            {
                valueFrequency[(int)card.cardValue]++;
            }
            if (CheckForStraightFlush(playerHand))
            {
                if (valueFrequency[12] > 0)
                {
                    playerHand.Rank = HandRank.RoyalFlush;
                    return true;
                }
            }
            return false;
        }
        public bool CheckForSpecialStraight(Dictionary<int, int> suitedCard)
        {
                for(int i = 0; i < 4; i++)
                {
                    if (!suitedCard.ContainsKey(i))
                    {
                        return false;
                    }
                    
                }
            if (!suitedCard.ContainsKey(12))
            { 
                //daca cumva contine asul
                return false;
            }
            return true;
        }
        public List<int> GetTieBreakers(List<Card> bestHand,HandRank Rank) // in cazul in care am aceeasi fomratie, verific care are prima carte mai mica decat cealalta
        {
            List<int> TieBreakers=new List<int>();
            Dictionary<int, int> cardFrequency= new Dictionary<int, int>();
            
            foreach (Card card in bestHand)
            {
                
                if (cardFrequency.ContainsKey((int)card.cardValue))
                {
                    cardFrequency[(int)card.cardValue]++;   
                }
                else
                {
                    cardFrequency.Add((int)card.cardValue, 1);
                }
            }
            if (Rank==HandRank.Straight || Rank==HandRank.StraightFlush)
            {
                if (CheckForSpecialStraight(cardFrequency))
                {
                    cardFrequency.Add(-1, 1);

                    cardFrequency.Remove(12);
                }
            }
            var sorted= cardFrequency.OrderByDescending(x=>x.Value).ThenByDescending(x=>x.Key);
            foreach(var item in sorted)
            {
                TieBreakers.Add(item.Key);
            }
            return TieBreakers;
        }
        public int DecideWinner(List<int> hand1, List<int> hand2)
        {
            for (int i = 0; i < hand1.Count; i++)
            {
                if (hand1[i] > hand2[i])
                {
                    return 1;
                }
                else if (hand1[i] < hand2[i])
                {
                    return -1;
                }
            }
            return 0;
        }
        public void TestTieBreakers()
        {
            void Test(string name, List<Card> hand1, List<Card> hand2,
                      HandRank rank, int expected)
            {
                List<int> tie1 = GetTieBreakers(hand1, rank);
                List<int> tie2 = GetTieBreakers(hand2, rank);

                int result = DecideWinner(tie1, tie2);

                Console.WriteLine($"--- {name} ---");
                Console.WriteLine($"Hand 1: {string.Join(", ", tie1)}");
                Console.WriteLine($"Hand 2: {string.Join(", ", tie2)}");
                Console.WriteLine($"Result: {result}");
                Console.WriteLine($"Expected: {expected}");
                Console.WriteLine(result == expected ? "PASS" : "FAIL");
                Console.WriteLine();
            }

            // Test 1: One Pair - K K 8 5 2 vs Q Q A 9 7
            Test(
                "One Pair",
                new List<Card>
                {
            new Card(Suit.HEARTS, (Value)11),
            new Card(Suit.SPADES, (Value)11),
            new Card(Suit.CLUBS, (Value)6),
            new Card(Suit.HEARTS, (Value)3),
            new Card(Suit.DIAMONDS, (Value)0)
                },
                new List<Card>
                {
            new Card(Suit.HEARTS, (Value)10),
            new Card(Suit.SPADES, (Value)10),
            new Card(Suit.CLUBS, (Value)12),
            new Card(Suit.HEARTS, (Value)7),
            new Card(Suit.DIAMONDS, (Value)5)
                },
                HandRank.OnePair,
                1
            );

            // Test 2: Two Pair - K K 8 8 A vs K K 7 7 A
            Test(
                "Two Pair",
                new List<Card>
                {
            new Card(Suit.HEARTS, (Value)11),
            new Card(Suit.SPADES, (Value)11),
            new Card(Suit.CLUBS, (Value)6),
            new Card(Suit.DIAMONDS, (Value)6),
            new Card(Suit.HEARTS, (Value)12)
                },
                new List<Card>
                {
            new Card(Suit.HEARTS, (Value)11),
            new Card(Suit.SPADES, (Value)11),
            new Card(Suit.CLUBS, (Value)5),
            new Card(Suit.DIAMONDS, (Value)5),
            new Card(Suit.HEARTS, (Value)12)
                },
                HandRank.TwoPair,
                1
            );

            // Test 3: Full House - 9 9 9 A A vs 8 8 8 K K
            Test(
                "Full House",
                new List<Card>
                {
            new Card(Suit.HEARTS, (Value)7),
            new Card(Suit.SPADES, (Value)7),
            new Card(Suit.CLUBS, (Value)7),
            new Card(Suit.DIAMONDS, (Value)12),
            new Card(Suit.HEARTS, (Value)12)
                },
                new List<Card>
                {
            new Card(Suit.HEARTS, (Value)6),
            new Card(Suit.SPADES, (Value)6),
            new Card(Suit.CLUBS, (Value)6),
            new Card(Suit.DIAMONDS, (Value)11),
            new Card(Suit.HEARTS, (Value)11)
                },
                HandRank.FullHouse,
                1
            );

            // Test 4: Special Straight - A 2 3 4 5 vs 2 3 4 5 6
            Test(
                "Special Straight",
                new List<Card>
                {
            new Card(Suit.HEARTS, (Value)12),
            new Card(Suit.SPADES, (Value)0),
            new Card(Suit.CLUBS, (Value)1),
            new Card(Suit.DIAMONDS, (Value)2),
            new Card(Suit.HEARTS, (Value)3)
                },
                new List<Card>
                {
            new Card(Suit.HEARTS, (Value)0),
            new Card(Suit.SPADES, (Value)1),
            new Card(Suit.CLUBS, (Value)2),
            new Card(Suit.DIAMONDS, (Value)3),
            new Card(Suit.HEARTS, (Value)4)
                },
                HandRank.Straight,
                -1
            );

            // Test 5: Equality
            Test(
                "Equality",
                new List<Card>
                {
            new Card(Suit.HEARTS, (Value)12),
            new Card(Suit.SPADES, (Value)12),
            new Card(Suit.CLUBS, (Value)11),
            new Card(Suit.DIAMONDS, (Value)10),
            new Card(Suit.HEARTS, (Value)9)
                },
                new List<Card>
                {
            new Card(Suit.CLUBS, (Value)12),
            new Card(Suit.DIAMONDS, (Value)12),
            new Card(Suit.HEARTS, (Value)11),
            new Card(Suit.SPADES, (Value)10),
            new Card(Suit.CLUBS, (Value)9)
                },
                HandRank.OnePair,
                0
            );
        }
    }
}
