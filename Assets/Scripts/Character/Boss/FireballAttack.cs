using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    public class FireballAttack : IBossAttack
    {
        public void ExecuteAttack(Boss boss)
        {
            boss.PlayAnimation(boss.m_HashJump);

            boss.AttackPlayAudio();

            boss.agent.enabled = false;

            boss.setGravity = false; // 중력 비활성화
            boss.StartCoroutine(MoveUpCoroutine(boss));
        }

        public void UpdateAttack(Boss boss)
        {

        }

        public void ShootfireProjectile(Boss boss)
        {
            GameObject fire = GetFireProjectile(boss);
            fire.transform.position = boss.fireStartPoint.position;
            fire.GetComponent<FireProjectile>().Initialize(boss.player.transform.position);
            boss.StartCoroutine(EndAttack(boss));
        }

        private GameObject GetFireProjectile(Boss boss)
        {
            foreach (GameObject fire in boss.GetFirePool())
            {
                if (!fire.activeInHierarchy)
                {
                    fire.SetActive(true);
                    return fire;
                }
            }

            GameObject newfire = Object.Instantiate(boss.FirePrefab);
            newfire.SetActive(false); // 비활성화 후 추가
            boss.GetFirePool().Enqueue(newfire);
            newfire.SetActive(true); // 다시 활성화
            return newfire;
        }

        private IEnumerator EndAttack(Boss boss)
        {
            yield return new WaitForSeconds(1f);
            boss.FinishAttack();
        }

        private IEnumerator MoveUpCoroutine(Boss boss)
        {
            float startY = boss.transform.position.y;
            float targetY = startY + 5f;
            float elapsedTime = 0f;

            boss._Controller.enabled = false;
            boss.setGravity = false; // 중력 비활성화

            while (elapsedTime < boss.duration)
            {
                float newY = Mathf.Lerp(startY, targetY, elapsedTime / boss.duration);
                boss.transform.position = new Vector3(boss.transform.position.x, newY, boss.transform.position.z);

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            boss.transform.position = new Vector3(boss.transform.position.x, targetY, boss.transform.position.z);

            boss.PlayAnimation(boss.m_HashAttack);
            ShootfireProjectile(boss);
        }
    }
}