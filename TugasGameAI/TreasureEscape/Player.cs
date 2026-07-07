using System;

namespace TreasureEscape
{
    public class Player
    {
        // Atribut Player
        public string Name { get; set; }
        public int HP { get; set; }
        public int Treasure { get; set; }

        // Constructor
        public Player(string name)
        {
            Name = name;
            HP = 100;
            Treasure = 0;
        }

        // Mengurangi HP Player
        public void TakeDamage(int damage)
        {
            HP -= damage;

            if (HP < 0)
                HP = 0;

            Console.WriteLine("Player terkena serangan!");
            Console.WriteLine("HP Player : " + HP);
        }

        // Menambah Treasure
        public void CollectTreasure()
        {
            Treasure++;
            Console.WriteLine("Treasure berhasil diambil!");
            Console.WriteLine("Jumlah Treasure : " + Treasure + "/5");
        }

        // Mengecek apakah player masih hidup
        public bool IsAlive()
        {
            return HP > 0;
        }

        // Menampilkan status player
        public void ShowStatus()
        {
            Console.WriteLine("\n===== STATUS PLAYER =====");
            Console.WriteLine("Nama      : " + Name);
            Console.WriteLine("HP        : " + HP);
            Console.WriteLine("Treasure  : " + Treasure + "/5");
            Console.WriteLine("==========================");
        }
    }
}