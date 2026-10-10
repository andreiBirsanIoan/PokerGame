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
        
        public void setPlayerHand(Hand hand)
        {
            this.playerHand = hand;
        }
        
    }
}
