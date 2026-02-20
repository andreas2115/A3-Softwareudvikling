namespace TicTacToe;

using System;
using TicTacToe.Interfaces;


/// <summary>
/// A basic board checker that will determine if for a given row, diagonal or column, if all of
/// the elements is equal to eachother and not equal to null. It will also determine if the board
/// is in a tied position.
/// </summary>
public class BoardChecker : IBoardChecker {

    /// <summary>
    /// Method that is used to check if all elements in a row is equal to eachother and is not
    /// equal to null.
    /// </summary>
    /// <param name="board">A given board.</param>
    /// <returns>
    /// True if there is a win where all identifiers in the row is equal else false.
    /// </returns>
    private bool IsRowWin(Board board) {
        for (int j = 0; j < board.Size; j++){
            var first = board.Get(0,j);
            if (first == null) {
                // a row with null in the first cell cannot be a winning row
                continue;
            }
            bool win = true;
            for (int i = 1; i < board.Size; i++){
                if (board.Get(i,j) != first){
                    win = false;
                    break;
                }
            }
            if (win) {
                return true;
            }
        }
        return false;
        
    }

    /// <summary>
    /// Method that is used to check if all elements in a column is equal to eachother and is not
    /// equal to null.
    /// </summary>
    /// <param name="board">A given board.</param>
    /// <returns>
    /// True if there is a win where all identifiers in the column is equal else false.
    /// </returns>
    private bool IsColWin(Board board) {
        for (int j = 0; j < board.Size; j++){
            var first = board.Get(j,0);
            if (first == null) {
                // a column with null in the first cell cannot be a winning column
                continue;
            }
            bool win = true;
            for (int i = 1; i < board.Size; i++){
                if (board.Get(j,i) != first){
                    win = false;
                    break;
                }
            }
            if (win) {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Method that is used to check if all elements in a diagonal is equal to eachother and is not
    /// equal to null. This diagonal will always be the two longest in a square.
    /// </summary>
    /// <param name="board">A given board.</param>
    /// <returns>
    /// True if there is a win where all identifiers in the diagonal is equal else false.
    /// </returns>
    private bool IsDiagWin(Board board) {
        bool win1 = true;
        bool win2 = true;
        var first = board.Get(0,0);
        if (first == null)
            win1 = false;
        for (int i = 1; i < board.Size; i++){
            if (board.Get(i, i) != first){
                win1 = false;
                break;
            }
        }
        // tjek other diagonal
        int last = board.Size - 1;
        var second = board.Get(0, last);
        if (second == null)
            win2 = false;
        for (int j = 1; j < board.Size; j++){
            if (board.Get(j, last-j) != second){
                win2 = false;
                break;
            }
        }

        return win1 || win2;
    }

    /// <summary>
    /// Method that will determine what the state of the board is. If there is a winner, a tied or
    /// the game is still inconclusive.
    /// </summary>
    /// <param name="board">A given board.</param>
    /// <returns> The state of the board.</returns>
    public BoardState CheckBoardState(Board board) {
        //check if there is a winner
        bool hasWinner = IsDiagWin(board) || IsColWin(board) || IsRowWin(board);
        if (hasWinner)
            return BoardState.Winner;
        //check if there are any empty cells left(game is still not finished)
        for (int i = 0; i < board.Size; i++){
            for (int j = 0; j < board.Size; j++){
                if (board.Get(i,j) == null){
                    return BoardState.Inconclusive;
                }
            }
        }
        //otherwise the game is tied
        return BoardState.Tied;
    }
}