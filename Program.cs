using POKER.Enums;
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
            Game game = new Game();
            Player p0 = new Player ( "Alex",1000 );
            Player p1 = new Player ("Bogdan", 1000);
            Player p2 = new Player ("Cristi", 1000);

            game.AddPlayer(p0);
            game.AddPlayer(p1);
            game.AddPlayer(p2);

            // 2. Pornesc mana (Dealer = p0, SmallBlind = p1, BigBlind = p2)
            game.StartHand();
            Console.WriteLine($"Stare dupa StartHand: {game.gameState} | Pot: {game.getPot()} | Bet masa: {game.GetBet()}");
            // --- RUNDA 1 ---
            // p0 (Dealer) da Call la Big Blind
            game.SubmitAction(p0, 0, PlayerActionType.Call, game.GetBet());
            // p1 (Small Blind) completeaza pana la Big Blind
            game.SubmitAction(p1, 1, PlayerActionType.Call, game.GetBet());
            // p2 (Big Blind) da Check
            game.SubmitAction(p2, 2, PlayerActionType.Check, 0);
            Console.WriteLine($"Stare dupa PreFlop: {game.gameState}"); // Ar trebui sa fie Flop
            // --- RUNDA 2---
            game.SubmitAction(p1, 1, PlayerActionType.Bet, 50);
            game.SubmitAction(p2, 2, PlayerActionType.Call, 50);
            game.SubmitAction(p0, 0, PlayerActionType.Call, 50);
            Console.WriteLine($"Stare dupa Flop: {game.gameState} | Pot: {game.getPot()}"); // Ar trebui sa fie Turn
            // --- RUNDA 3: Turn ---
            game.SubmitAction(p1, 1, PlayerActionType.Check, 0);
            game.SubmitAction(p2, 2, PlayerActionType.Check, 0);
            game.SubmitAction(p0, 0, PlayerActionType.Check, 0);
            Console.WriteLine($"Stare dupa Turn: {game.gameState}"); // Ar trebui sa fie River
            //RUNDA 4:
            game.SubmitAction(p1, 1, PlayerActionType.Check, 0);
            game.SubmitAction(p2, 2, PlayerActionType.Check, 0);
            game.SubmitAction(p0, 0, PlayerActionType.Check, 0);
            Console.WriteLine($"Stare finala: {game.gameState}"); // Ar trebui sa fie Showdown
            foreach (var p in game.GetPlayers())
            {
                Console.WriteLine($"{p.Name}: {p.Money} fise");
            }
        }

    }
}
