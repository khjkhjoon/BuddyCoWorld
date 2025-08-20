using UnityEngine;
using UnityEngine.AI;

namespace Buddyco
{
    public class NPCCombatState : INPCState
    {
        private PlayerController player;
        private float followDistance;
        private NavMeshAgent agent;
        private Animator m_Animator;

        public NPCCombatState(PlayerController player, float followDistance)
        {
            this.player = player;
            this.followDistance = followDistance;
        }


        public void EnterState(NPCController npc)
        {
            npc.BecomeEnemy();
            m_Animator = npc.Animator;
            agent = npc.GetComponent<NavMeshAgent>();
            agent.isStopped = false;
            m_Animator.SetBool(NPCController.hashMoveState, true);
        }

        public void UpdateState(NPCController npc)
        {
            FollowingPlayer(npc);
        }

        public void ExitState(NPCController npc)
        {
            agent.isStopped = true;
            m_Animator.SetBool(NPCController.hashMoveState, false);
        }

        private void FollowingPlayer(NPCController npc)
        {
            if (npc.Player != player)
            {
                player = npc.Player;
            }
            if (player != null)
            {
                // 플레이어와 NPC 간의 거리 계산
                float distanceToPlayer = Vector3.Distance(npc.transform.position, player.transform.position);

                // 플레이어와 너무 가까워지지 않도록 'stoppingDistance'로 설정
                if (distanceToPlayer > followDistance)
                {
                    npc.agent.stoppingDistance = followDistance; // 지정된 거리까지 다가가도록 설정
                    npc.agent.SetDestination(player.transform.position); // 매 프레임마다 플레이어의 위치로 이동
                }
                else
                {
                    npc.agent.stoppingDistance = 0.5f; // 공격할 때는 약간의 간격을 둔다
                    npc.agent.ResetPath();  // 너무 가까워지면 멈춤
                    AttackPlayer(npc); // 공격 애니메이션 트리거
                }
            }
        }

        private void AttackPlayer(NPCController npc)
        {
            m_Animator.SetTrigger(NPCController.hashAttack);
        }

    }
}
