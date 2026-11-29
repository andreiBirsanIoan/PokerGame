using POKER.Enums;
using System.Collections.Generic;

namespace POKER.GameLogic
{
    public class BettingManager
    {
        private void IsBetting(Player p, int amount, ref int roundPot)
        {
            if (p.Money - amount <= 0)
            {
                p.state = PlayerState.AllIn;
                p.bet += p.Money;
                p.totalBet += p.Money;
                roundPot += p.Money;
                p.Money = 0;
            }
            else
            {
                p.Money -= amount;
                p.bet += amount;
                p.totalBet += amount;
                roundPot += amount;
            }
        }

        private bool Check(Player p, int tableBet)
        {
            if (p.bet == tableBet)
            {
                p.actionType = PlayerActionType.Check;
                return true;
            }
            return false;
        }

        private bool Call(Player p, int tableBet, ref int roundPot)
        {
            int amountToCall = tableBet - p.bet;

            if (amountToCall > 0 && p.Money >= amountToCall)
            {
                IsBetting(p, amountToCall, ref roundPot);
                p.actionType = PlayerActionType.Call;
                return true;
            }
            return false;
        }

        private bool Bet(Player p, int bet, ref int tableBet, ref int roundPot)
        {
            if (tableBet == 0 && bet > 0 && p.Money >= bet)
            {
                p.actionType = PlayerActionType.Bet;
                IsBetting(p, bet, ref roundPot);
                tableBet = p.bet;
                return true;
            }
            return false;
        }

        private bool Raise(Player p, int bet, ref int tableBet, ref int roundPot)
        {
            int betRaise = bet - p.bet;
            if (p.Money >= betRaise && bet > tableBet && tableBet > 0 && betRaise > 0)
            {
                p.actionType = PlayerActionType.Raise;
                IsBetting(p, betRaise, ref roundPot);
                tableBet = p.bet;
                return true;
            }
            return false;
        }

        private bool Fold(Player p)
        {
            p.actionType = PlayerActionType.Fold;
            p.state = PlayerState.Folded;
            return true;
        }

        private bool AllIn(Player p, ref int tableBet, ref int roundPot)
        {
            int amount = p.Money;
            if (amount <= 0)
                return false;

            IsBetting(p, amount, ref roundPot);
            p.actionType = PlayerActionType.AllIn;
            if (p.bet > tableBet)
            {
                tableBet = p.bet;
            }
            return true;
        }

        public void PostBlind(Player p, int blindAmount, ref int tableBet, ref int roundPot)
        {
            IsBetting(p, blindAmount, ref roundPot);
            if (p.bet > tableBet)
            {
                tableBet = p.bet;
            }
        }

        private void ResetActionAfterRaise(List<Player> players, int playerIndex)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].state == PlayerState.Playing && playerIndex != i)
                {
                    players[i].actionType = PlayerActionType.None;
                }
            }
        }

        public bool checkForRoundOver(List<Player> players, int tableBet)
        {
            foreach (Player p in players)
            {
                if (p.state == PlayerState.Playing && (p.actionType == PlayerActionType.None || p.bet != tableBet))
                {
                    return false;
                }
            }
            return true;
        }

        public void resetBet(List<Player> players)
        {
            foreach (Player p in players)
            {
                if (p.state == PlayerState.Playing)
                {
                    p.bet = 0;
                    p.actionType = PlayerActionType.None;
                }
            }
        }

        public bool ProcessAction(Player p, int playerIndex, ref int tableBet, ref int roundPot, int currentPlayer, int bet, PlayerActionType action, List<Player> players)
        {
            if (playerIndex != currentPlayer || p.state != PlayerState.Playing)
            {
                return false;
            }
            switch (action)
            {
                case PlayerActionType.Check:
                    return Check(p, tableBet);
                case PlayerActionType.Call:
                    return Call(p, tableBet, ref roundPot);
                case PlayerActionType.Bet:
                    if (Bet(p, bet, ref tableBet, ref roundPot))
                    {
                        ResetActionAfterRaise(players, playerIndex);
                        return true;
                    }
                    return false;
                case PlayerActionType.Raise:
                    if (Raise(p, bet, ref tableBet, ref roundPot))
                    {
                        ResetActionAfterRaise(players, playerIndex);
                        return true;
                    }
                    return false;
                case PlayerActionType.Fold:
                    return Fold(p);
                case PlayerActionType.AllIn:
                    int prevTableBet = tableBet;
                    if (AllIn(p, ref tableBet, ref roundPot))
                    {
                        if (tableBet > prevTableBet)
                            ResetActionAfterRaise(players, playerIndex);
                        return true;
                    }
                    return false;
            }
            return false;
        }
    }
}