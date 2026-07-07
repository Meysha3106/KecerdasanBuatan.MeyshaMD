using System;

namespace TreasureEscape
{
    public class Treasure
    {
        // Jumlah treasure yang harus dikumpulkan
        public int TotalTreasure { get; private set; }

        public Treasure()
        {
            TotalTreasure = 5;
        }

        // Mengecek apakah semua treasure sudah dikumpulkan
        public bool IsCompleted(Player player)
        {
            return player.Treasure >= TotalTreasure;
        }

        // Menampilkan sisa treasure
        public void ShowTreasure(Player player)
        {
            Console.WriteLine("\n===== TREASURE =====");
            Console.WriteLine("Treasure : " + player.Treasure + "/" + TotalTreasure);
            Console.WriteLine("====================");
        }
    }
}