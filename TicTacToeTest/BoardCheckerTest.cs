namespace TicTacToeTest;

using NUnit.Framework;
using TicTacToe;
using System;

public class BoardCheckerTest {

    public Board board;
    public BoardChecker boardChecker;

    [SetUp]
    public void Setup() {
        board = new Board(3);
        boardChecker = new BoardChecker();
    }

    [Test]
    public void DiagonalWinTest() {
        var winningBoard = new Board(3);
        var lossingBoard = new Board(3);
        // check that insertion is succesfull
        Assert.That(winningBoard.Get(0, 0), Is.Null);
        winningBoard.TryInsert(0,0, PlayerIdentifier.Cross);
        Assert.That(winningBoard.Get(0, 0), Is.EqualTo(PlayerIdentifier.Cross));
        winningBoard.TryInsert(1,1, PlayerIdentifier.Cross);
        winningBoard.TryInsert(2,2, PlayerIdentifier.Cross);
        // IsDiagWin(winningBoard) should now return that boardstate is winner
        // IsDiagWin(lossingboard) should return that boardstate is inconclusive
        Assert.That(boardChecker.CheckBoardState(winningBoard), Is.EqualTo(BoardState.Winner));
        Assert.That(boardChecker.CheckBoardState(lossingBoard), Is.EqualTo(BoardState.Inconclusive));
    }

    [Test]
    public void RowWinTest() {
        var winningBoard = new Board(3);
        var lossingBoard = new Board(3);
        // check that insertion is succesfull
        Assert.That(winningBoard.Get(0, 0), Is.Null);
        winningBoard.TryInsert(0,0, PlayerIdentifier.Cross);
        Assert.That(winningBoard.Get(0, 0), Is.EqualTo(PlayerIdentifier.Cross));
        winningBoard.TryInsert(1,0, PlayerIdentifier.Cross);
        winningBoard.TryInsert(2,0, PlayerIdentifier.Cross);
        // IsDiagWin(winningBoard) should now return that boardstate is winner
        // IsDiagWin(lossingboard) should return that boardstate is inconclusive
        Assert.That(boardChecker.CheckBoardState(winningBoard), Is.EqualTo(BoardState.Winner));
        Assert.That(boardChecker.CheckBoardState(lossingBoard), Is.EqualTo(BoardState.Inconclusive));
    }
    
    [Test]
    public void ColumnWinTest() {
        var winningBoard = new Board(3);
        var lossingBoard = new Board(3);
        // check that insertion is succesfull
        Assert.That(winningBoard.Get(0, 0), Is.Null);
        winningBoard.TryInsert(0,0, PlayerIdentifier.Cross);
        Assert.That(winningBoard.Get(0, 0), Is.EqualTo(PlayerIdentifier.Cross));
        winningBoard.TryInsert(0,1, PlayerIdentifier.Cross);
        winningBoard.TryInsert(0,2, PlayerIdentifier.Cross);
        // IsDiagWin(winningBoard) should now return that boardstate is winner
        // IsDiagWin(lossingboard) should return that boardstate is inconclusive
        Assert.That(boardChecker.CheckBoardState(winningBoard), Is.EqualTo(BoardState.Winner));
        Assert.That(boardChecker.CheckBoardState(lossingBoard), Is.EqualTo(BoardState.Inconclusive));
    }

    [Test]
    public void InconclusiveTest() {
        var board = new Board(3);
        // check that insertion is succesfull
        Assert.That(board.Get(0, 0), Is.Null);
        board.TryInsert(0,0, PlayerIdentifier.Cross);
        Assert.That(board.Get(0, 0), Is.EqualTo(PlayerIdentifier.Cross));
        // IsDiagWin(board) should return that boardstate is inconclusive
        Assert.That(boardChecker.CheckBoardState(board), Is.EqualTo(BoardState.Inconclusive));
    }


    // x o x
    // o x o
    // o x o
    // should be tied
    [Test]
    public void TiedTest() {
        var board = new Board(3);
        // check that insertion is succesfull
        Assert.That(board.Get(0, 0), Is.Null);
        board.TryInsert(0,0, PlayerIdentifier.Cross);
        Assert.That(board.Get(0, 0), Is.EqualTo(PlayerIdentifier.Cross));
        board.TryInsert(2,0, PlayerIdentifier.Cross);
        board.TryInsert(1,1, PlayerIdentifier.Cross);
        board.TryInsert(1,2, PlayerIdentifier.Cross);
        board.TryInsert(1,0, PlayerIdentifier.Naught);
        board.TryInsert(0,1, PlayerIdentifier.Naught);
        board.TryInsert(2,1, PlayerIdentifier.Naught);
        board.TryInsert(0,2, PlayerIdentifier.Naught);
        board.TryInsert(2,2, PlayerIdentifier.Naught);
        Assert.That(boardChecker.CheckBoardState(board), Is.EqualTo(BoardState.Tied));
    }
}
