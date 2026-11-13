using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection.Emit;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POKER
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Application.EnableVisualStyles();
            // Application.SetCompatibleTextRenderingDefault(false);
            //Player player = new Player("Andrei",2000);
            //Player dealer=new Player("Alex",500);
            //Deck deck = new Deck();
            //List<Player> playerHands = new List<Player>();
            //deck.shuffleDeck();
            //List<Card> Board = new List<Card>();
            //player.fillHand(deck);
            //foreach(Card c1 in player.getPlayerHand().getHand())
            //{
            //    Console.WriteLine(c1.cardSuit + " " + c1.cardValue);
            //}
            //dealer.fillHand(deck);
            //for (int i = 0; i < 3; i++)
            //{
            //    Card card = deck.drawCard();
            //    Board.Add(card);       
            //    player.AddCard(card);
            //    dealer.AddCard(card);
            //}     //dau primele 3 carti pe masa
            //Card c=deck.drawCard();
            //Board.Add(c);
            //player.AddCard(c);
            //dealer.AddCard(c);
            //c = deck.drawCard();
            //Board.Add(c);
            //player.AddCard(c);
            //dealer.AddCard(c);
            //Console.WriteLine("CARDS ON THE TABLE: ");
            //foreach (Card card in Board)
            //{
            //    Console.WriteLine(card.cardValue + " " + card.cardSuit);
            //}
            //HandEvaluator hand = new HandEvaluator();
            //Hand bestHand = hand.getBestHand(player.getPlayerHand());
            //player.setPlayerHand(bestHand);
            //playerHands.Add(player);
            //Hand bestHand1=hand.getBestHand(dealer.getPlayerHand());
            //dealer.setPlayerHand(bestHand1);
            //playerHands.Add(dealer);
            //foreach (Player p in playerHands)
            //{

            //        Console.WriteLine("\n");
            //        foreach (Card c2 in p.getPlayerHand().getHand())
            //        {
            //            Console.WriteLine(c2.cardValue + " " + c2.cardSuit);
            //        }
            //       Console.WriteLine(p.getPlayerHand().getHandRank());

            //}
            //List<Player> Winner = new List<Player>();
            //Winner=hand.decideOnWinner(playerHands);
            //foreach(Player p in Winner)
            //{
            //    Console.WriteLine(p.Name);
            //}
            //=====================IMPORTANT PE MAINE===============
            // De creat clasa Game pentru runde și de legat controalele din Windows FormsDe creat clasa Game pentru runde și de legat controalele din Windows Forms (DONE)
            // Application.Run(new Form1());

            Console.WriteLine("=== TEST LOCAL POKER GAME ===");

            // 1. Instanțiem jocul
            Game game = new Game();

            // 2. Adăugăm jucători folosind constructorul tău
            //game.players.Add(new Player("Alex", 500));
            //game.players.Add(new Player("Bogdan", 500));
            //game.players.Add(new Player("Cristi", 500));

            //// 3. Rulăm o mână cap-coadă
            //game.playGame();


            //Console.WriteLine("\n=== MASA S-A ÎNCHEIAT CU SUCCES ===");
            //Console.ReadLine();
            game.playGame();
        }

        }
}
