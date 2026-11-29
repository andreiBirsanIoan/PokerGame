using POKER.Enums;
using POKER.GameLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POKER
{
    
    public class Game
    {
        public GameState gameState {  get; set; } //etapa curenta (blinds,flop etc)
        private int bet; // pariul din runda curenta
        private int roundPot;//miza mainii curente

        private Deck deck; //pachetul de carti
        private BettingManager bettingManager = new BettingManager();
        private int currentPlayerIndex = 0; //al carui jucator este randul
        private List<Player> players { get; set; }=new List<Player>(); //lista de jucatori
        private List<Card> board;   //lista de 5 carti comune puse pe masa
        private HandEvaluator Hand=new HandEvaluator(); //evaluatorul mainii
        public int GetBet()
        {
            return bet;
        }
        public int getPot()
        {
            return roundPot;
        }
        public void playGame()
        {
            Hand.TestTieBreakers();

        }
        public void AddPlayer(Player player)
        {
            players.Add(player);
        }
        public IReadOnlyList<Player> GetPlayers()
        {
            return players.AsReadOnly();
        }
        private void NextPlayer()
        {
            if (players.Count == 0)
                return;
            int firstFound = -1;
            for (int i =1; i < players.Count; i++)
            {
                int nextIndex = (currentPlayerIndex + i)%players.Count;
                if (players[nextIndex].state == Enums.PlayerState.Playing)
                {
                    firstFound = nextIndex;
                    break;
                }
            }
            if (firstFound == -1)
            {
                return;
            }
            currentPlayerIndex= firstFound;
            
        }
        private void CreateFinalHand()
        {
            foreach (Player player in players)
            {
                if (player.state != PlayerState.Folded)
                {
                    foreach (Card c in board)
                    {
                        player.AddCard(c);
                    }
                }
            }
        }
        private void SelectBlinds()
        {
            if (gameState == GameState.Blinds)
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
            foreach (Player p in players)
            {
                p.fillHand(deck);
            }
        }
        private void RevealCards(int number)
        {
            while (number!=0)
            {
                board.Add(deck.DrawCard());
                number--;
            }
        }
        private void CreateNewHand()
        {
            deck = new Deck();
            deck.ShuffleDeck();
            board = new List<Card>();
            bet = 0;
            roundPot = 0;

            foreach (Player p in players)
            {
                p.clearPlayerHand();
                p.bet = 0;
                p.totalBet = 0;
                p.actionType = PlayerActionType.None;
                if (p.Money > 0)
                {
                    p.state = PlayerState.Playing;
                }
            }
        }
        public void StartHand(int smallBlindAmount=20,int bigBlindAmount=40)
        {
            CreateNewHand();
            SelectBlinds();
            int smallBlind =players.FindIndex(p=>p.role==PlayerRole.SmallBlind);
            int bigBlind = players.FindIndex(p => p.role == PlayerRole.BigBlind);
            bettingManager.PostBlind(players[smallBlind], smallBlindAmount, ref bet, ref roundPot);
            bettingManager.PostBlind(players[bigBlind], bigBlindAmount, ref bet, ref roundPot);
            currentPlayerIndex = (bigBlind + 1) % players.Count;
            DealCards();
            gameState = GameState.PreFlop;
        }
        public void SubmitAction(Player player,int playerIndex, PlayerActionType action, int betAmount)
        {
            if(!bettingManager.ProcessAction(player, playerIndex,ref bet, ref roundPot,currentPlayerIndex, betAmount, action, players))
            {
                return;
            }
            NextPlayer();
            if (bettingManager.checkForRoundOver(players,bet))
            {
                gameState = gameState + 1;
                bet = 0;
                bettingManager.resetBet(players);
                currentPlayerIndex = players.FindIndex(p => p.role == PlayerRole.Dealer);
                NextPlayer();
                switch (gameState)
                {
                    case GameState.Flop:
                        RevealCards(3);
                        break;
                    case GameState.Turn:
                        RevealCards(1);
                        break;
                    case GameState.River:
                        RevealCards(1);
                        break;
                    case GameState.Showdown:
                        CreateFinalHand();
                        
                        Hand.DecideOnWinner(players, roundPot);
                        break;
                }
            }
        }
    }
}
