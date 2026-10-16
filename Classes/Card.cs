using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POKER
{

     
    
    internal class Card
    {
        public Suit cardSuit { get; set; }
        public Value cardValue { get; set; }
        public Card(Suit s, Value v)
        {
            this.cardSuit = s;
            this.cardValue = v;
        }
        public override string ToString()
        {
            return $"{cardValue} of {cardSuit}";
        }

    }
}
