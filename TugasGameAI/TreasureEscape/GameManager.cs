using System;

namespace TreasureEscape
{
    
    public class GameManager
    {
        private Player player;
        private Enemy enemy;
        private Treasure treasure;

        private int moveCount = 0;

        public void StartGame()
        {
            Console.Clear();

            Console.WriteLine("==============================");
            Console.WriteLine("       TREASURE ESCAPE");
            Console.WriteLine("==============================");

            Console.Write("\nMasukkan Nama Player : ");
            string nama = Console.ReadLine();

            player = new Player(nama);
            enemy = new Enemy();
            treasure = new Treasure();

            enemy.Idle();

            bool gameRunning = true;

            while (gameRunning)
            {
                Console.WriteLine("\n==============================");
                Console.WriteLine("1. Bergerak");
                Console.WriteLine("2. Ambil Treasure");
                Console.WriteLine("3. Lihat Status");
                Console.WriteLine("4. Keluar");
                Console.Write("Pilihan : ");

                int pilih;

                if (!int.TryParse(Console.ReadLine(), out pilih))
                {
                    Console.WriteLine("Input tidak valid!");
                    continue;
                }

                switch (pilih)
                {
                    case 1:

                        Console.WriteLine("\nPlayer bergerak...");

                        moveCount++;

                        if (moveCount == 1)
                        {
                            Console.WriteLine("Player memasuki area kuil...");
                            enemy.Patrol();
                        }
                        else if (moveCount == 2)
                        {
                            Console.WriteLine("NPC melihat Player!");
                            enemy.Chase();
                        }
                        else
                        {
                            Console.WriteLine("Player terlalu dekat dengan NPC!");
                            enemy.Attack(player);
                        }

                        // Cek apakah HP player habis
                        if (!player.IsAlive())
                        {
                            Console.WriteLine("\n==================");
                            Console.WriteLine("   GAME OVER");
                            Console.WriteLine("==================");
                            gameRunning = false;
                        }

                        break;

                    case 2:

                        if (player.Treasure < 5)
                        {
                            player.CollectTreasure();
                        }
                        else
                        {
                            Console.WriteLine("Semua treasure sudah diambil.");
                        }

                        if (treasure.IsCompleted(player))
                        {
                            Console.WriteLine("\n==================");
                            Console.WriteLine("     YOU WIN");
                            Console.WriteLine("==================");
                            Console.WriteLine("Seluruh treasure berhasil dikumpulkan!");
                            gameRunning = false;
                        }

                        break;

                    case 3:

                        player.ShowStatus();
                        treasure.ShowTreasure(player);

                        break;

                    case 4:

                        Console.WriteLine("\nTerima kasih telah bermain.");
                        gameRunning = false;

                        break;

                    default:

                        Console.WriteLine("Pilihan tidak tersedia.");
                        break;
                }
            }
        }
    }
}