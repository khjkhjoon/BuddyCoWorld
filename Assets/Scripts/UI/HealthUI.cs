using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

namespace Buddyco
{
    public class HealthUI : MonoBehaviour
    {
        public Slider HPBar;
        public RectTransform HPBar_RT;
        public TMP_Text HPText;

        private Damageable damageable;
        private Damageable damageableTarget;

        private float shakeDuration = 0.1f;  // 흔들림 지속 시간
        private float shakeMagnitude = 10f;  // 흔들림 강도

        private void Start()
        {   
            HPBar_RT = HPBar.GetComponent<RectTransform>();
            // 모든 NPC를 찾고, OnBecameEnemy 이벤트를 구독합니다.
            foreach (Character c in Object.FindObjectsByType<Character>(FindObjectsSortMode.None))
            {
                c.OnBecameEnemy += HandleBecameEnemy; // 이벤트 구독
            }

            foreach (Character c in Object.FindObjectsByType<Character>(FindObjectsSortMode.None))
            {
                c.OnBecameEnemy += HandleBecameEnemy; // 이벤트 구독
                
                NPCController npcController = c.GetComponent<NPCController>();

                if (npcController != null && npcController.currentState is NPCCombatState)
                {
                    Damageable d = npcController.GetComponent<Damageable>();
                    if (d != null)
                    {
                        BindTo(d);
                        break;
                    }
                }
            }
        }

        private void HandleBecameEnemy(Character c)
        {
            if (this.CompareTag("Player"))
            {
                return; // Player는 처리하지 않음
            }

            // HPBar와 HPBar_RT가 활성화된 상태인지 확인
            if (HPBar.gameObject.activeSelf && HPBar_RT.gameObject.activeSelf)
            {
                // 코루틴을 통해 Damageable을 설정하고 UI를 업데이트
                StartCoroutine(HandleBecameEnemyCoroutine(c));
            }
        }

        // 코루틴을 사용해 Damageable을 설정하고 UI를 안전하게 업데이트
        private IEnumerator HandleBecameEnemyCoroutine(Character c)
        {
            // C의 Damageable을 가져옵니다.
            damageable = c.GetComponent<Damageable>();

            // Damageable이 null이 아니면
            if (damageable != null)
            {
                if (damageable != null)
                {
                    BindTo(damageable);
                    yield return null;
                }
            }
        }

        public void BindTo(Damageable target)
        {
            if (damageableTarget != null)
            {
                // 기존 연결 제거
                damageableTarget.OnReceiveDamage.RemoveListener(OnTargetDamaged);
                damageableTarget.OnDeath.RemoveListener(OnTargetDamaged);
            }

            damageableTarget = target;

            if (damageableTarget != null)
            {
                damageableTarget.OnReceiveDamage.AddListener(OnTargetDamaged);
                damageableTarget.OnDeath.AddListener(OnTargetDamaged);
            }

            UpdateHealthUI(target); // 바로 UI 반영
        }

        private void OnTargetDamaged()
        {
            UpdateHealthUI(damageableTarget);
        }

        // Health UI를 업데이트하는 메서드
        public void UpdateHealthUI(Damageable damageable)
        {
            if (damageable == null || damageable != damageableTarget)
                return;

            // 체력 비율 계산
            float healthPercentage = (float)damageable.currentHitPoints / damageable.MaxHitPoints;

            if (HPBar.gameObject.activeSelf && HPBar_RT.gameObject.activeSelf)
            {
                // HPBar의 값이 부드럽게 변하도록 Coroutine을 사용
                StartCoroutine(SmoothHealthBarUpdate(HPBar.value, healthPercentage));

                // 흔들림 효과
                StartCoroutine(ShakeCoroutine());
            }

            // 텍스트 업데이트
            HPText.text = $"{damageable.currentHitPoints} / {damageable.MaxHitPoints}";
        }

        private IEnumerator SmoothHealthBarUpdate(float startValue, float endValue)
        {
            float elapsedTime = 0f;
            float duration = 0.1f; // 체력바가 업데이트되는 시간 (0.5초)

            while (elapsedTime < duration)
            {
                // 체력바의 값을 부드럽게 보간 (선형 보간)
                HPBar.value = Mathf.Lerp(startValue, endValue, elapsedTime / duration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // 최종값으로 설정
            HPBar.value = endValue;
        }

        private IEnumerator ShakeCoroutine()
        {
            Vector3 originalPosition = HPBar_RT.localPosition;

            float elapsedTime = 0f;
            while (elapsedTime < shakeDuration)
            {
                // 랜덤하게 X, Y 방향으로 흔들리게 설정
                float offsetX = Random.Range(-shakeMagnitude, shakeMagnitude);
                float offsetY = Random.Range(-shakeMagnitude, shakeMagnitude);

                // HPBar의 위치를 흔들리게 설정
                HPBar_RT.localPosition = originalPosition + new Vector3(offsetX, offsetY, 0);

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // 원래 위치로 복귀
            HPBar_RT.localPosition = originalPosition;
        }
    }
}
