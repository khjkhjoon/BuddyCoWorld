namespace Buddyco
{
    public class NPCDeathState : INPCState
    {
        private PlayerController player;
        private float followDistance;

        public NPCDeathState(PlayerController player, float followDistance)
        {
            this.player = player;
            this.followDistance = followDistance;
        }
        public void EnterState(NPCController npc)
        {

        }

        public void ExitState(NPCController npc)
        {

        }

        public void UpdateState(NPCController npc)
        {

        }
    }
}