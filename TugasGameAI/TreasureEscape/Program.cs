using System;

namespace TreasureEscape
{
    class Program
    {
        static void Main(string[] args)
        {
            GameManager game = new GameManager();
            game.StartGame();

            Console.ReadKey();
        }
    }
}