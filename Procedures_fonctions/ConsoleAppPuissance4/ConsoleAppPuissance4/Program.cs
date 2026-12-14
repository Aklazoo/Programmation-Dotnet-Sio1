namespace ConsoleAppPuissance4
{
    internal class Program
    {

        static bool VerticalAlign(int[,] gameTab)
            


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
                Console.WriteLine("+---+---+---+---+---+---+---+");
                Console.Write("|  ");

                for (int j = 0; j < tab.GetLength(1); j++)
                {
                    Console.Write(PlayerToChar(tab[i, j]));
                    Console.Write("|  ");

                }
                Console.WriteLine();   
            }
            Console.WriteLine("+---+---+---+---+---+---+---+");
            Console.WriteLine("  1   2   3   4   5   6   7");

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
            }
        }


    }
}


