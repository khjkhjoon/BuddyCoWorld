namespace Buddyco
{
    public interface INPCState
    {
        void EnterState(NPCController npc);
        void UpdateState(NPCController npc);
        void ExitState(NPCController npc);
    }
}