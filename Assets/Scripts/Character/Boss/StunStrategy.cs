using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Buddyco
{
    public class StunStrategy : IBossAttack
    {
        public void ExecuteAttack(Boss boss)
        {
            boss.AttackEnd();
            boss.StartCoroutine(StunCoroutine(boss));
        }

        private IEnumerator StunCoroutine(Boss boss)
        {
            yield return new WaitForSeconds(3f);
            boss.PlayAnimation(boss.m_Stun, false);
            boss.FinishAttack();
        }

        public void UpdateAttack(Boss boss)
        {

        }
    }
}