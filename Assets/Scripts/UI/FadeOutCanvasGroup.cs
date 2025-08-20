using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    public class FadeOutCanvasGroup : MonoBehaviour
    {
        public float stayDuration = 3f;    // UI가 그대로 보이는 시간
        public float fadeDuration = 1.5f;  // 페이드 아웃 시간
        
        private CanvasGroup canvasGroup;

        void Start()
        {
            canvasGroup = GetComponent<CanvasGroup>();

            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            // 먼저 3초 동안 유지 후, 페이드 아웃 시작
            StartCoroutine(FadeOutCoroutine());
        }
        
        private void OnEnable()
        {
            StartCoroutine(FadeOutCoroutine());
        }

        private IEnumerator FadeOutCoroutine()
        {
            // 3초 동안 유지
            yield return new WaitForSeconds(stayDuration);

            float startTime = Time.time;

            // 페이드 아웃 진행 (1.5초 동안)
            while (Time.time - startTime < fadeDuration)
            {
                float t = (Time.time - startTime) / fadeDuration;
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);

                yield return null;
            }

            // 페이드 아웃이 끝나면 오브젝트 비활성화
            gameObject.SetActive(false);
        }
    }
}