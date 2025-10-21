using System;

namespace TripsTrapsTrull
{
    public class Game
    {
        public char[,] Board { get; private set; } = new char[3, 3];
        public char CurrentPlayer { get; private set; } = 'X';

        public Game()
        {
            Board = new char[3, 3];
        }

        public bool MakeMove(int row, int col)
        {
            if (Board[row, col] != '\0')
                return false;

            Board[row, col] = CurrentPlayer;
            CurrentPlayer = (CurrentPlayer == 'X') ? 'O' : 'X';
            return true;
        }

        public bool CheckWinner(out char winner)
        {
            // Проверка рядов
            for (int r = 0; r < 3; r++)
            {
                if (Board[r, 0] != '\0' && Board[r, 0] == Board[r, 1] && Board[r, 1] == Board[r, 2])
                {
                    winner = Board[r, 0];
                    return true;
                }
            }

            // Проверка столбцов
            for (int c = 0; c < 3; c++)
            {
                if (Board[0, c] != '\0' && Board[0, c] == Board[1, c] && Board[1, c] == Board[2, c])
                {
                    winner = Board[0, c];
                    return true;
                }
            }

            // Проверка диагоналей
            if (Board[0, 0] != '\0' && Board[0, 0] == Board[1, 1] && Board[1, 1] == Board[2, 2])
            {
                winner = Board[0, 0];
                return true;
            }
            if (Board[0, 2] != '\0' && Board[0, 2] == Board[1, 1] && Board[1, 1] == Board[2, 0])
            {
                winner = Board[0, 2];
                return true;
            }

            winner = '\0';
            return false;
        }

        public bool IsDraw()
        {
            foreach (var cell in Board)
                if (cell == '\0')
                    return false;
            return true;
        }

        public void RandomizeStarter()
        {
            Random rnd = new Random();
            CurrentPlayer = rnd.Next(2) == 0 ? 'X' : 'O';
        }
    }
}
