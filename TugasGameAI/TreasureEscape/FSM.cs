using System;

namespace TreasureEscape
{
    // Daftar state NPC
    public enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Attack
    }

    public class FSM
    {
        private EnemyState currentState;

        public FSM()
        {
            currentState = EnemyState.Idle;
        }

        // Mengubah state NPC
        public void ChangeState(EnemyState newState)
        {
            currentState = newState;
            Console.WriteLine("\n>> NPC berubah ke state : " + currentState);
        }

        // Mengambil state saat ini
        public EnemyState GetState()
        {
            return currentState;
        }

        // Menampilkan aksi sesuai state
        public void ExecuteState()
        {
            switch (currentState)
            {
                case EnemyState.Idle:
                    Console.WriteLine("NPC sedang diam.");
                    break;

                case EnemyState.Patrol:
                    Console.WriteLine("NPC sedang berpatroli.");
                    break;

                case EnemyState.Chase:
                    Console.WriteLine("NPC mengejar Player!");
                    break;

                case EnemyState.Attack:
                    Console.WriteLine("NPC menyerang Player!");
                    break;
            }
        }
    }
}