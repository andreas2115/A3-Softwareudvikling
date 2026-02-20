using System;

namespace SortingCards;

public class Card : IComparable<Card> {
    // rank is the value of the card, 1 is ace, and 11, 12, 13 is facecards
    public int rank = 0;
    // The suit is the type of card. 1=spades, 2=Hearts, 3=clubs, 4=diamonds
    public int suit = 0;

    public Card(int rank, int suit) {
        this.rank = rank;
        this.suit = suit;
    }

    // If suits are different, sort cards based on the suit enumeration. 
    // If suits are identiacal, sort cards based on their rank. 
    // Sorted as lowest suit/rank first. 
    // The IComparable contract defines that CompareTo has to return:
    // < 0 if X is less than y.
    // 0 if X is equal to y.
    // > 0 if X is larger than y. 
    // for the Sort() to work correctly.

    public int CompareTo(Card c) {
        if (c == null){
            return 1;
        }
        if (this.suit != c.suit){
            return  this.suit - c.suit;
        }
        else{
            return  this.rank - c.rank;
        }
    }

    public override string ToString() {
        return $"{this.rank}, {this.suit}";
    }
}