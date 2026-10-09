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
            Player player = new Player("Andrei",2000);
            Player dealer=new Player("Alex",500);
            Deck deck = new Deck();
            deck.shuffleDeck();
            List<Card> Board = new List<Card>();
            player.fillHand(deck);
            dealer.fillHand(deck);
            for (int i = 0; i < 3; i++)
            {
                Card card = deck.drawCard();
                Board.Add(card);       
                player.AddCard(card);
                dealer.AddCard(card);
            }     
            Card c=deck.drawCard();
            Board.Add(c);
            player.AddCard(c);
            dealer.AddCard(c);
            c = deck.drawCard();
            Board.Add(c);
            player.AddCard(c);
            dealer.AddCard(c);
            Console.WriteLine("\n");
            Console.WriteLine("CARDS ON THE TABLE: ");
            foreach (Card card in Board)
            {
                Console.WriteLine(card.cardValue + " " + card.cardSuit);
            }
            //Console.WriteLine("\n");
            //Console.WriteLine("DEALER HAND: ");
            //foreach (Card card in dealer.getPlayerHand().getHand())
            //{
            //    Console.WriteLine(card.cardValue + " " + card.cardSuit);
            //}
            Console.WriteLine("\n");
            Console.WriteLine("PLAYER HAND: ");
            foreach (Card card in player.getPlayerHand().getHand())
            {
                Console.WriteLine(card.cardValue + " " + card.cardSuit);
            }
            player.checkForPair(player.getPlayerHand());
            Console.WriteLine(player.getPlayerHand().getHandRank());
        }
    }
}
