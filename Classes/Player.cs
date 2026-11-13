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
        
        Hand playerHand;
        public PlayerRole role { get; set; }
        public int Money { get; set; }
        public String Name { get; set; }
        public bool isFolded {  get; set; }
        public Player(string name,int money)
        {
            playerHand = new Hand();
            Money = money; 
            Name = name;
        }
        public void fillHand(Deck deck)
        {
            while (playerHand.GetHand().Count < 2)
            {
                playerHand.AddCard(deck.DrawCard()); 
            }
        }
        public void AddCard(Card c)
        {
            playerHand.AddCard(c);
            
        }
        public Hand getPlayerHand()
        {
            return playerHand;
        }
        
        public void setPlayerHand(Hand hand)
        {
            this.playerHand = hand;
        }

        public void clearPlayerHand()
        {
            playerHand.GetHand().Clear();
            isFolded = false; // Resetez și Fold la o mână nouă
        }
    }
}
