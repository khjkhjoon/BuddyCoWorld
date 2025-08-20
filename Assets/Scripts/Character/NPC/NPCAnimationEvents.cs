using UnityEngine;

namespace Buddyco
{
    public class NPCAnimationEvents : MonoBehaviour
    {
        private NPCController npc;
        private void Start()
        {
            npc = GetComponentInParent<NPCController>();
        }
        public void AttackBegin()
        {
            npc.AttackBegin();
        }

        public void AttackEnd()
        {
            npc.AttackEnd();
        }
    }
}