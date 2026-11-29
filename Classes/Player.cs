using POKER.Enums;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POKER
{
    
    public class Player
    {
        bool isFolded;
        Hand playerHand;
        public PlayerActionType actionType { get; set; }
        public PlayerRole role { get; set; }
        public int Money { get; set; }
        public int bet {  get; set; }
        public String Name { get; set; }
        public PlayerState state {  get; set; }
        public int totalBet {  get; set; }
        public Player(string name,int money)
        {
            playerHand = new Hand();
            Money = money; 
            Name = name;
            state = PlayerState.Playing;
            actionType = PlayerActionType.None;
            bet = 0;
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
