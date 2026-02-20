namespace TicTacToeTest;

using NUnit.Framework;
using TicTacToe;
using TicTacToe.IO;


public class CursorTest {
    private Cursor cursor;

    [SetUp]
    public void Setup() {
        var keyToMoveMap = new KeyToMoveMap('i', 'k', 'j', 'l', 'q', ' ');
        cursor = new Cursor(3, keyToMoveMap);
        cursor.MoveDown();
        cursor.MoveRight();
    }

    [Test]
    public void CursorCenterTest() {
        Assert.True(cursor.position.X == 1 && cursor.position.Y == 1);
    }

    [Test]
    public void MoveUpTest() {
        while (cursor.position.Y > cursor.Min){
            int oldPos = cursor.position.Y;
            cursor.MoveUp();
            Assert.That(cursor.position.Y, Is.EqualTo(oldPos - 1));
        }
        cursor.MoveUp();
        Assert.That(cursor.position.Y, Is.EqualTo(cursor.Min));
    }

    [Test]
    public void MoveDownTest() {
        while (cursor.position.Y < cursor.Max){
            int oldPos = cursor.position.Y;
            cursor.MoveDown();
            Assert.That(cursor.position.Y, Is.EqualTo(oldPos + 1));
        }
        cursor.MoveDown();
        Assert.That(cursor.position.Y, Is.EqualTo(cursor.Max));
    }
    
    [Test]
    public void MoveLeftTest() {
        while (cursor.position.X > cursor.Min){
            int oldPos = cursor.position.X;
            cursor.MoveLeft();
            Assert.That(cursor.position.X, Is.EqualTo(oldPos - 1));
        }
        cursor.MoveLeft();
        Assert.That(cursor.position.X, Is.EqualTo(cursor.Min));
    }        
        

    [Test]
    public void MoveRightTest() {
        while (cursor.position.X < cursor.Max){
            int oldPos = cursor.position.X;
            cursor.MoveRight();
            Assert.That(cursor.position.X, Is.EqualTo(oldPos + 1));
        }
        cursor.MoveRight();
        Assert.That(cursor.position.X, Is.EqualTo(cursor.Max));
    }   
}
