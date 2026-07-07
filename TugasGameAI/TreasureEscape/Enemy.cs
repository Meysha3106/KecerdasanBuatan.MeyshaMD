using System;

namespace TreasureEscape
{
    public class Enemy
    {
        private FSM fsm;

        // Constructor
        public Enemy()
        {
            fsm = new FSM();
        }

        // NPC mulai berpatroli
        public void Patrol()
        {
            fsm.ChangeState(EnemyState.Patrol);
            fsm.ExecuteState();
        }

        // NPC mengejar player
        public void Chase()
        {
            fsm.ChangeState(EnemyState.Chase);
            fsm.ExecuteState();
        }

        // NPC menyerang player
        public void Attack(Player player)
        {
            fsm.ChangeState(EnemyState.Attack);
            fsm.ExecuteState();

            player.TakeDamage(20);
        }

        // NPC diam
        public void Idle()
        {
            fsm.ChangeState(EnemyState.Idle);
            fsm.ExecuteState();
        }

        // Mengambil state saat ini
        public EnemyState GetCurrentState()
        {
            return fsm.GetState();
        }
    }
}