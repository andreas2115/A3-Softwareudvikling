using NUnit.Framework;
using TicTacToe;
using SortingCards;
namespace DevTest;


public class Cardstest {
    private Card cardLow;
    private Card cardHigh;

    [SetUp]
    public void setup(){
        cardLow = new Card(1,1);
        cardHigh = new Card(13,1);
    }

    [Test]
    public void CompareTo_test(){
        //high.CompareTo(low) ->  (> 0)
        //low.CompareTo(high) -> (< 0)
        //low.CompareTO(low) -> (0)
        int result1 = cardHigh.CompareTo(cardLow);
        int result2 = cardLow.CompareTo(cardHigh);
        int result3 = cardLow.CompareTo(cardLow);
        Assert.That(result1, Is.GreaterThan(0));
        Assert.That(result2, Is.LessThan(0));
        Assert.That(result3, Is.EqualTo(0));
        Console.WriteLine("The CompareTo() method worked!");
    }



}

