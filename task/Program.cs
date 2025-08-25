using System;

namespace task
{
    class Program
    {
        static void Main(string[] args)
        {
            string[,] board;
            int playerXScore = 0;
            int playerOScore = 0;
            bool xTurn = true;

            while (true)
            {
                board = new string[3, 3];
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        board[i, j] = "[ ]";

                bool gameEnded = false;

                while (!gameEnded)
                {
                    Console.Clear();
                    Console.WriteLine("TIC TAC TOE");
                    Console.WriteLine($"Player X Score: {playerXScore} | Player O Score: {playerOScore}");
                    PrintBoard(board);

                    Console.WriteLine($"It's {(xTurn ? "Player X" : "Player O")}'s turn.");
                    Console.WriteLine("Enter row,col (0-2), or 'r' to reset scores & board, or press Ctrl+R to reset only the board:");

                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                    if (keyInfo.Key == ConsoleKey.R && keyInfo.Modifiers.HasFlag(ConsoleModifiers.Control))
                    {
                        break;
                    }
                    else if (keyInfo.KeyChar == 'r' || keyInfo.KeyChar == 'R')
                    {
                        
                        playerXScore = 0;
                        playerOScore = 0;
                        break;
                    }
                    else
                    {
                        Console.Write(keyInfo.KeyChar);
                        string restInput = Console.ReadLine();
                        string userInput = keyInfo.KeyChar + restInput;

                        string[] parts = userInput.Split(',');
                        if (parts.Length != 2 ||
                            !int.TryParse(parts[0], out int row) ||
                            !int.TryParse(parts[1], out int col) ||
                            row < 0 || row > 2 || col < 0 || col > 2)
                        {
                            Console.WriteLine("\nInvalid input. Press any key to try again.");
                            Console.ReadKey();
                            continue;
                        }

                        if (board[row, col] != "[ ]")
                        {
                            Console.WriteLine("\nThat cell is already taken! Press any key to try again.");
                            Console.ReadKey();
                            continue;
                        }

                        board[row, col] = xTurn ? "[X]" : "[O]";

                        
                        if (CheckWin(board, xTurn ? "[X]" : "[O]"))
                        {
                            Console.Clear();
                            PrintBoard(board);
                            Console.WriteLine($"{(xTurn ? "Player X" : "Player O")} wins!");
                            if (xTurn) playerXScore++;
                            else playerOScore++;
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                        }

                       
                        if (IsDraw(board))
                        {
                            Console.Clear();
                            PrintBoard(board);
                            Console.WriteLine("It's a draw!");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey();
                            break;
                        }

                        xTurn = !xTurn;
                    }
                }
            }
        }

        static void PrintBoard(string[,] board)
        {
            Console.WriteLine();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(board[i, j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        static bool CheckWin(string[,] b, string symbol)
        {
            for (int i = 0; i < 3; i++)
            {
                if (b[i, 0] == symbol && b[i, 1] == symbol && b[i, 2] == symbol) return true;
                if (b[0, i] == symbol && b[1, i] == symbol && b[2, i] == symbol) return true;
            }
            if (b[0, 0] == symbol && b[1, 1] == symbol && b[2, 2] == symbol) return true;
            if (b[0, 2] == symbol && b[1, 1] == symbol && b[2, 0] == symbol) return true;
            return false;
        }

        static bool IsDraw(string[,] b)
        {
            foreach (var cell in b)
            {
                if (cell == "[ ]") return false;
            }
            return true;
        }
    }
}
