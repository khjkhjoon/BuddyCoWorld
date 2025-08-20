using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    public class SpinAttack : IBossAttack
    {
        private float time;
        public void ExecuteAttack(Boss boss)
        {
            boss.AttackPlayAudio();

            boss.PlayAnimation(boss.m_HashSpin);
            boss.setGravity = false;
            boss._Controller.enabled = false;
            boss.agent.enabled = true;
            boss.agent.speed = 0f;

            time = 0;

            boss.StartCoroutine(ApplyStunAfterDelay(boss, 5f));
        }

        public void UpdateAttack(Boss boss)
        {
            FollowingPlayer(boss);
        }

        private void FollowingPlayer(Boss boss)
        {
            if (boss.player != null)
            {
                UpdateSpeed(boss);
                // 플레이어의 위치를 계속 추적
                if (boss.agent.enabled && boss.agent.isOnNavMesh)
                {
                    boss.agent.SetDestination(boss.player.transform.position);
                }
            }
        }

        private void UpdateSpeed(Boss boss)
        {
            time += Time.deltaTime;
            float t = Mathf.Clamp01(3 / time);
            float tt = t * t;
            boss.agent.speed = Mathf.Lerp(0, 2, tt);
        }

        private IEnumerator ApplyStunAfterDelay(Boss boss, float delay)
        {
            yield return new WaitForSeconds(delay);

            boss.needStun = true;
            boss.agent.enabled = false;
            boss._Controller.enabled = true;
            boss.AttackEnd();
            boss.PlayAnimation(boss.m_Stun, true);
            boss.FinishAttack();
        }
    }
}