using System;
using System.Collections.Generic;
using BoardGameFramework.Core;

namespace BoardGameFramework.AI
{
    /// <summary>
    /// A generic AI strategy that looks for an immediate winning move.
    /// Acts as a base class for more specialized strategies like NTTT.
    /// </summary>
    public class ComputerMoveLogic : IComputerStrategy
    {
        protected readonly Random _rnd = new Random();

        // 'virtual' allows child classes like NumericalTicTacToeStrategy to override this
        public virtual (int row, int col, int value) SelectMove(IBoard board, string token, List<int> availableNumbers)
        {
            // Safeguard: Ensure we have moves to make
            if (availableNumbers == null || availableNumbers.Count == 0)
            {
                // For games without numerical values (Gomoku), we use a default value of 0
                int defaultVal = 0;
                var win = FindWinningMove(board, token, defaultVal);
                if (win != null) return (win.Value.row, win.Value.col, defaultVal);
            }
            else
            {
                // Try to find a winning move using any of the available numbers
                foreach (int val in availableNumbers)
                {
                    var winningPos = FindWinningMove(board, token, val);
                    if (winningPos != null)
                    {
                        return (winningPos.Value.row, winningPos.Value.col, val);
                    }
                }
            }

            // Fallback: Pick a random valid position
            var validPositions = GetAllValidMoves(board);
            var randomPos = validPositions[_rnd.Next(validPositions.Count)];

            // Use a random available number if applicable, otherwise 0
            int finalVal = (availableNumbers != null && availableNumbers.Count > 0)
                ? availableNumbers[_rnd.Next(availableNumbers.Count)]
                : 0;

            return (randomPos.row, randomPos.col, finalVal);
        }

        // 'protected' means child classes can use this tool without rewriting it
        protected (int row, int col)? FindWinningMove(IBoard board, string token, int value)
        {
            var validMoves = GetAllValidMoves(board);
            string valString = value.ToString();

            foreach (var (row, col) in validMoves)
            {
                // 1. Simulate the move
                board.PlaceMove(row, col, valString);

                // 2. Check if this results in a win using the interface method
                bool wins = board.CheckWin(row, col, valString);

                // 3. Undo the move to keep the board clean
                board.ClearCell(row, col);

                if (wins)
                    return (row, col);
            }

            return null;
        }

        protected List<(int row, int col)> GetAllValidMoves(IBoard board)
        {
            var moves = new List<(int row, int col)>();

            for (int r = 0; r < board.Rows; r++)
            {
                for (int c = 0; c < board.Cols; c++)
                {
                    // Using IBoard.IsCellEmpty directly
                    if (board.IsCellEmpty(r, c))
                        moves.Add((r, c));
                }
            }

            return moves;
        }
    }
}