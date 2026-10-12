using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POKER
{
    
    internal class Game
    {
        public GameState gameState {  get; set; }
        public int bet { get; set; }
        public int roundPot {  get; set; }
        private Deck deck;
        public List<Player> players { get; set; }=new List<Player>();
        private List<Card> board;
        private HandEvaluator Hand=new HandEvaluator();
        public void playGame()
        {
            //resetare pachet si maini
            CreateNewHand();
            //creare blinds
            SelectBlinds();
            //cartile pentru fiecare jucator
            DealCards();
            //Prima runda de betting
            BettingRound(bet);
            //Arata primele 3 carti de pe masa + runda bet
            RevealCards(3);
            BettingRound(bet);
            RevealCards(1);
            BettingRound(bet);
            RevealCards(1);
            BettingRound(bet);
            CreateFinalHand();
          

            Console.WriteLine("\n--- REZULTAT FINAL ---");
            Hand.decideOnWinner(players);
            //RevealWinners();

        }
        private void CreateFinalHand()
        {
            foreach (Player player in players)
            {
                foreach(Card c in board)
                {
                    player.AddCard(c);
                }
            }
        }
        private void SelectBlinds()
        {
            if (gameState == GameState.NewGame)
            {
                players[0].role = PlayerRole.Dealer;
                players[1].role = PlayerRole.SmallBlind;
                players[2].role = PlayerRole.BigBlind;
            }
            else
            {
                int Dealer = players.FindIndex(p => p.role == PlayerRole.Dealer);
                Dealer++;
                players[Dealer%players.Count].role = PlayerRole.Dealer;
                players[(Dealer + 1)%players.Count].role = PlayerRole.SmallBlind;
                players[(Dealer + 2)%players.Count].role = PlayerRole.BigBlind;
                for (int i = 0; i < players.Count; i++)
                {
                    if (players[i].role != PlayerRole.SmallBlind && players[i].role != PlayerRole.BigBlind
                        && players[i].role!=PlayerRole.Dealer)
                    {
                        players[i].role = PlayerRole.Player;
                    }
                }
            }
        }
        private void DealCards()
        {
            foreach (Player p in players) {
                p.fillHand(deck);
            }
        }
        private void BettingRound(int bet)
        {
            foreach (Player p in players)
            {
                if (!p.isFolded)
                {
                    if(p.Money>= bet)
                    {
                        p.Money -= bet;
                        roundPot += bet;
                    }
                }
            }
                
            }
        private void RevealCards(int number)
        {
            while (number!=0)
            {
                board.Add(deck.drawCard());
                number--;
            }
        }
        private void CreateNewHand()
        {
            deck = new Deck();
            foreach (Player p in players)
            {
                p.clearPlayerHand();
            }
            board= new List<Card>();
        }
        //private void RevealWinners()
        //{
        //    List<Player>Winners=Hand.decideOnWinner(players);
        //    foreach(Player p in Winners)
        //    {
        //        Console.WriteLine(p.Name);
        //    }
        //}
    }
}
