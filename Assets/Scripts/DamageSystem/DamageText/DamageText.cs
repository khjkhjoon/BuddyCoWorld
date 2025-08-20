using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Buddyco
{
    public class DamageText : MonoBehaviour
    {
        [SerializeField] private TMP_Text damageText;
        [SerializeField] private float moveSpeed = 1f;
        [SerializeField] private float lifeTime = 1f;
        [SerializeField] private float fadeTime = 0.5f;

        private Transform cameraTransform;
        private float timer;
        private Vector3 direction;
        private Color originalColor;

        private void Awake()
        {
            cameraTransform = Camera.main.transform;
        }

        public void Initialize(int damage, Vector3 position, bool isPlayerAttack)
        {
            transform.position = position;
            damageText.text = damage.ToString();
            
            // 공격자 유형에 따라 색상 설정
            originalColor = isPlayerAttack ? Color.red : Color.yellow;
            damageText.color = originalColor;
            
            // 랜덤한 방향 설정 (약간 위로)
            direction = new Vector3(Random.Range(-0.5f, 0.5f), 1f, 0f).normalized;
            timer = 0f;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (cameraTransform != null)
            {
                transform.rotation = Quaternion.LookRotation(transform.position - cameraTransform.position);
            }

            timer += Time.deltaTime;
            
            // 이동
            transform.position += direction * moveSpeed * Time.deltaTime;
            
            // 페이드 아웃
            if (timer > lifeTime - fadeTime)
            {
                float alpha = 1 - (timer - (lifeTime - fadeTime)) / fadeTime;
                damageText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            }
            
            // 수명 종료
            if (timer >= lifeTime)
            {
                DamageTextPool.Instance.ReturnDamageText(this);
            }
        }
    }
}