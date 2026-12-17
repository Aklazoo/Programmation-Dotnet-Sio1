using System.ComponentModel.Design;
using System.Drawing;
using System.Reflection;

namespace ConsoleAppPuissance4
{
    internal class Program
    {

        static bool DiagonaleGaucheAlign(int[,] gameTab)
        {
            for (int i = 0; i < gameTab.GetLength(0) - 3; i++)
            {
                for (int j = 0; j < gameTab.GetLength(1) - 3; j++)
                    if (gameTab[i, j] != 0 &&
                        gameTab[i, j] == gameTab[i + 1, j + 1] &&
                        gameTab[i, j] == gameTab[i + 2, j + 2] &&
                        gameTab[i, j] == gameTab[i + 3, j + 3])
                    {
                        return true;
                    }
            }
            return false;
        }

        static bool DiagonaleDroiteAlign(int[,] gameTab)
        {
            for (int i = 3; i < gameTab.GetLength(0); i++)
            {
                for (int j = 0; j < gameTab.GetLength(1) - 3; j++)
                    if (gameTab[i, j] != 0 &&
                        gameTab[i, j] == gameTab[i - 1, j + 1] &&
                        gameTab[i, j] == gameTab[i - 2, j + 2] &&
                        gameTab[i, j] == gameTab[i - 3, j + 3])
                    {
                        return true;
                    }
            }
            return false;
        }


        static bool HorizontalAlign(int[,] gameTab)
        {
            for (int i = 0; i < gameTab.GetLength(0); i++)
            {
                for (int j = 0; j < gameTab.GetLength(1) - 3; j++)
                    if (gameTab[i, j] != 0 &&
                        gameTab[i, j] == gameTab[i, j + 1] &&
                        gameTab[i, j] == gameTab[i, j + 2] &&
                        gameTab[i, j] == gameTab[i, j + 3])
                    {
                        return true;
                    }
            }
            return false;
        }


        static bool VerticalAlign(int[,] gameTab)
        {
            for (int i = 0; i < gameTab.GetLength(0) - 3; i++)
            {
                for (int j = 0; j < gameTab.GetLength(1); j++)
                {
                    if (gameTab[i, j] != 0 &&
                        gameTab[i, j] == gameTab[i + 1, j] &&
                        gameTab[i, j] == gameTab[i + 2, j] &&
                        gameTab[i, j] == gameTab[i + 3, j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }



        static void PlayColumn(int[,] tab, int colonne, int player)
        {
            for (int i = tab.GetLength(0) - 1; i >= 0; i--)
            {
                if (tab[i, colonne] == 0)
                {
                    tab[i, colonne] = player;
                    break;
                }
            }
        }


        static bool IsFull(int[,] tab, int colonne)
        {
            for (int i = 0; i < tab.GetLength(0); i++)
            {
                if (tab[i, colonne] == 0)
                {
                    return false;
                }
            }
            return true;
        }

        static int NextPlayer(int player)
        {
            if (player == 1)
            {
                return 2;
            }
            else if (player == 2)
            {
                return 1;
            }
            else
            {
                return 1;
            }
        }



        static void DisplayGame(int[,] tab)
        {
            for (int i = 0; i < tab.GetLength(0); i++)

            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("+---+---+---+---+---+---+---+");
                Console.Write("|  ");

                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    if (tab[i, j] == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }
                    else if (tab[i, j] == 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }

                    Console.Write(PlayerToChar(tab[i, j]));

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("|  ");

                }
                Console.WriteLine();
            }
            Console.WriteLine("+---+---+---+---+---+---+---+");
            Console.WriteLine("  1   2   3   4   5   6   7");
            Console.ResetColor();

        }


        static char PlayerToChar(int player)
        {
            if (player == 1)
            {
                return 'X';
            }
            else if (player == 2)
            {
                return 'O';
            }
            else
            {
                return ' ';
            }
        }
        static void NewGame(int[,] tab)
        {

            for (int i = 0; i < tab.GetLength(0); i++)
            {

                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    tab[i, j] = 0;
                }

            }
        }


        static void Main(string[] args)
        {
            int[,] gameTab = new int[6, 7];
            int currentPlayer = 1;
            bool gameOver = false;

            NewGame(gameTab);

            while (!gameOver)
            {
                Console.Clear();
                DisplayGame(gameTab);

                Console.WriteLine($"\nJoueur {currentPlayer} ({PlayerToChar(currentPlayer)}), choisissez une colonne (1-7) :");

                int colonne = int.Parse(Console.ReadLine()) - 1;

                if (colonne >= 0 && colonne < gameTab.GetLength(1) && !IsFull(gameTab, colonne))
                {

                    PlayColumn(gameTab, colonne, currentPlayer);

                    currentPlayer = NextPlayer(currentPlayer);
                }
                else
                {
                    Console.WriteLine("Coup invalide ou colonne pleine ! Appuyez sur Entrée pour rejouer.");
                    Console.ReadLine();
                }
                int winner = 0;
                if (VerticalAlign(gameTab))
                {
                    winner = NextPlayer(currentPlayer);
                    gameOver = true;

                }
                if (HorizontalAlign(gameTab))
                {
                    winner = NextPlayer(currentPlayer);
                    gameOver = true;
                }
                if (DiagonaleDroiteAlign(gameTab))
                {
                    winner = NextPlayer(currentPlayer);
                    gameOver = true;
                }
                if (DiagonaleGaucheAlign(gameTab))
                {
                    winner = NextPlayer(currentPlayer);
                    gameOver = true;
                }

                if (winner != 0)
                {
                    Console.Clear();
                    DisplayGame(gameTab);
                    Console.WriteLine($"\nLe joueur {winner} ({PlayerToChar(winner)}) a gagné !");
                    Console.WriteLine("Appuyez sur Entrée pour quitter.");
                    Console.ReadLine();



                }


            }

        }


    }

}
