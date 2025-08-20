using System.Collections;
using UnityEngine;

namespace Buddyco
{
    public class BossPatternController : MonoBehaviour
    {
        public Boss boss;
        private bool isAttacking = false;

        public void StartCombat()
        {
            StartCoroutine(AttackRoutine());
        }

        IEnumerator AttackRoutine()
        {
            while (true)
            {
                if (!isAttacking)
                {
                    isAttacking = true;
                    if (boss.needStun)
                    {
                        boss.SetAttackStrategy(boss.stunStrategy); 
                        boss.needStun = false; 
                    }
                    else
                    {
                        ChangeAttackPattern(); 
                    }

                    yield return StartCoroutine(Attack());
                }
                yield return new WaitUntil(() => boss.IsAttackFinished()); 
                yield return new WaitForSeconds(1f); 
            }
        }

        void ChangeAttackPattern()
        {
            int randomIndex = Random.Range(0, 3);

            switch(randomIndex)
            {
                case 0:
                    boss.SetAttackStrategy(boss.spinAttack);
                    break;
                case 1:
                    boss.SetAttackStrategy(boss.fireballAttack);
                    break;
                case 2:
                    boss.SetAttackStrategy(boss.chargeAttack);
                    break;
                default:
                    break;
            }

        }

        IEnumerator Attack()
        {
            isAttacking = true;
            boss.StartAttack();

            yield return new WaitUntil(() => boss.IsAttackFinished()); // 공격이 끝날 때까지 대기
            isAttacking = false;
        }
    }
}
