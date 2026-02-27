namespace TicTacToeTest;

using NUnit.Framework;
using TicTacToe;
using TicTacToe.IO;


public class CursorTest {
    private Cursor cursor;

    [SetUp]
    public void Setup() {
        var keyToMoveMap = new KeyToMoveMap('i', 'k', 'j', 'l', 'q', ' ');
        cursor = new Cursor(5, keyToMoveMap);
        cursor.MoveDown();
        cursor.MoveDown();
        cursor.MoveRight();
        cursor.MoveRight();
    }

    [Test]
    public void CursorCenterTest() {
        Assert.True(cursor.position.X == 2 && cursor.position.Y == 2);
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


    // checks that when moved into a corner, that the curser can only move in 2 directions
    [Test]
    public void CornerPosTest(){
        while (cursor.position.X > cursor.Min){
            cursor.MoveLeft();
        }
        while (cursor.position.Y > cursor.Min){
            cursor.MoveUp();
        }
        // assert that the curser is in the top left corner. 
        Assert.That(cursor.position.X, Is.EqualTo(cursor.Min));
        Assert.That(cursor.position.Y, Is.EqualTo(cursor.Min));
        // try to move up and left which should not be possible
        // therefore the position should not change
        int oldPosX = cursor.position.X;
        int oldPosY = cursor.position.Y;
        cursor.MoveLeft();
        cursor.MoveUp();
        Assert.That(cursor.position.X, Is.EqualTo(oldPosX));
        Assert.That(cursor.position.Y, Is.EqualTo(oldPosY));
        // move the cursor down and right which has to be possible
        oldPosX = cursor.position.X;
        oldPosY = cursor.position.Y;
        cursor.MoveDown();
        cursor.MoveRight();
        Assert.That(cursor.position.X, Is.EqualTo(oldPosX+1));
        Assert.That(cursor.position.Y,Is.EqualTo(oldPosY+1));
    }

    // checks that the curser can move multiple moves in all directions
    [Test]
    public void CenterPosTest(){
        // make sure that the board is larger than 5 (index 4) for the test to make sence. 
        Assert.True(cursor.Max >= 4);
        //CursorCenterTest() already makes sure that the cursor is centered.
        int oldPosY = cursor.position.Y;
        cursor.MoveDown();
        cursor.MoveDown();
        Assert.True(cursor.position.Y == oldPosY+2);
        int oldPosX = cursor.position.X;
        cursor.MoveRight();
        cursor.MoveRight();
        Assert.True(cursor.position.X == oldPosX+2); 
        oldPosY = cursor.position.Y;
        cursor.MoveUp();
        cursor.MoveUp();
        Assert.True(cursor.position.Y == oldPosY-2);
        oldPosX = cursor.position.X;
        cursor.MoveLeft();
        cursor.MoveLeft();
        Assert.True(cursor.position.X == oldPosX-2); 
        // back in the center
        Assert.True(cursor.position.X == 2 && cursor.position.Y == 2);
    }

    
    [Test]
    public void TransitionalTest(){
        // move the cursor 1 step from an edge
        while (cursor.position.Y < cursor.Max - 1){
            int oldPos = cursor.position.Y;
            cursor.MoveDown();
            Assert.That(cursor.position.Y, Is.EqualTo(oldPos + 1));
        }
        // move the cursor 2 additional steps and check that it does not exceed the max
        cursor.MoveDown();
        Assert.That(cursor.position.Y, Is.EqualTo(cursor.Max));
        cursor.MoveDown();
        Assert.That(cursor.position.Y, Is.EqualTo(cursor.Max));
    }
    
}
