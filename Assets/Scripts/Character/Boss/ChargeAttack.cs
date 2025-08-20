using System.Collections;
using UnityEngine;

namespace Buddyco
{
    public class ChargeAttack : IBossAttack
    {
        private Vector3 direction;
        private Vector3 moveVector;
        private float speed = 5f;
        private float time;

        private bool isRebounding = false; // 반동 중인지 여부
        private float reboundTime = 0.3f;  // 반동 지속 시간
        private float reboundTimer = 0f;   // 반동 시간 체크용
        public void ExecuteAttack(Boss boss)
        {
            time = 0;

            boss.AttackPlayAudio();

            boss.agent.enabled = false;
            boss.setGravity = true;

            boss.PlayAnimation(boss.m_HashCharge);
            direction = (boss.player.transform.position - boss.transform.position);
            direction.y = 0f;

            // 벡터를 정규화하여 방향만 추출
            direction = direction.normalized;
            moveVector = direction * speed * Time.deltaTime;

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            boss.transform.rotation = targetRotation;
        }

        public void UpdateAttack(Boss boss)
        {
            time += Time.deltaTime;

            if (boss._Controller == null || !boss._Controller.enabled) return;

            if (isRebounding) // 반동 중이면
            {
                reboundTimer += Time.deltaTime;
                moveVector = Vector3.zero;
                
                if (reboundTimer >= reboundTime) // 반동 시간이 끝나면
                {
                    isRebounding = false;
                    boss.StartCoroutine(ApplyStunAfterDelay(boss, 0.1f));
                }
                else
                {
                    boss._Controller.Move(-direction * (speed * 2f) * Time.deltaTime);
                }
                return;
            }

            if (direction != Vector3.zero && time >= 2)
            {

                CollisionFlags flags = boss._Controller.Move(moveVector);

                if ((flags & CollisionFlags.Sides) != 0) // 벽 충돌 감지
                {
                    boss.PlayAnimation(boss.m_Stun, true);
                    isRebounding = true;
                    reboundTimer = 0f;
                    boss.needStun = true;

                    boss.PlayAnimation(boss.m_AttackEnd);
                }
                else if (time >= 10) // 시간이 지나면 공격 종료
                {
                    boss.AttackEnd();
                    boss.PlayAnimation(boss.m_AttackEnd);
                    boss.FinishAttack();
                }
            }
        }

        private IEnumerator ApplyStunAfterDelay(Boss boss, float delay)
        {
            yield return new WaitForSeconds(delay);

            boss.AttackEnd();
            boss.PlayAnimation(boss.m_AttackEnd);
            boss.FinishAttack();
        }
    }
}