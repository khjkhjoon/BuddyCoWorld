using UnityEngine;

namespace Buddyco
{
    public class NPCIdleState : INPCState
    {
        private PlayerController player;
        private float followDistance;

        public NPCIdleState(PlayerController player, float followDistance)
        {
            this.player = player;
            this.followDistance = followDistance;
        }
        public void EnterState(NPCController npc)
        {
            npc.agent.isStopped = true;
        }

        public void UpdateState(NPCController npc)
        {

            //npc.ChangeState(new NPCCombatState()); 싸우기 누르면 바뀌도록
        }

        public void ExitState(NPCController npc)
        {
            Debug.Log("NPC: Idle 상태 종료");
        }
    }

}