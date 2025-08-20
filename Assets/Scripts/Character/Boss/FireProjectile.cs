using System.Collections;
using System.Collections.Generic;
using Buddyco.Message;
using UnityEngine;

namespace Buddyco
{
    public class FireProjectile : MonoBehaviour
    {
        public float speed = 10f;

        [SerializeField]
        private int amount = 0;
        private Vector3 direction;

        public void Initialize(Vector3 targetPosition)
        {
            // 방향 벡터 계산 (목표 위치 - 현재 위치)
            direction = (targetPosition - transform.position);

            // 벡터를 정규화하여 방향만 추출
            direction = direction.normalized;

            // 회전 (목표를 바라보도록 회전)
            Quaternion rotation = Quaternion.LookRotation(direction); // 방향 벡터를 기준으로 회전

            transform.rotation = rotation * Quaternion.Euler(0, 180, 0);  // y축 회전값을 추가

            gameObject.SetActive(true); // 활성화
        }

        void Update()
        {
            // 방향이 정상적으로 계산되었고, 매번 업데이트 되지 않도록 수정
            if (direction != Vector3.zero)
            {
                // 투사체를 목표 방향으로 이동
                transform.position += direction * speed * Time.deltaTime;
            }

            if (this.transform.position.y < -5)
                Deactivate();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == 0) 
            {
                Deactivate();
            }

            Damageable damageable = other.GetComponent<Damageable>();
            if (damageable != null && other.gameObject.layer == 6) 
            {
                // ApplyDamage를 호출하여 데미지 처리
                var damageData = new Damageable.DamageMessage
                {
                    damager = this,
                    amount = amount,  // 데미지 양 설정
                    damageSource = transform.position,
                    direction = direction,
                    throwing = true,
                    stopCamera = false
                };

                damageable.ApplyDamage(damageData);

                Deactivate();
            }
        }

        private void Deactivate()
        {
            gameObject.SetActive(false);
        }
    }
}
