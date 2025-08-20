using System.Collections;
using UnityEngine;

namespace Buddyco
{
    public class Gatherable : MonoBehaviour, IInteractable
    {
        public GatherData gatherData;

        public void Interact()
        {
            if (!PlayerController.instance.isGathering)
            {
                PlayerController.instance.targetGatherable = this; // 현재 상호작용 대상 설정
                PlayerController.instance.StartCoroutine(PlayerController.instance.GatherCoroutine(this));
                StartCoroutine(GatherCoroutine());
            }
        }

        public string GetName()
        {
            return gatherData.itemName != null ? gatherData.itemName : "알 수 없는";
        }

        private IEnumerator GatherCoroutine()
        {
            yield return new WaitUntil(() => !PlayerController.instance.isGathering);

            if (!PlayerController.instance.isGatheringCancelled) // 채집이 완료된 경우에만 실행
            {
                OnGatherComplete();
            }
        }

        private void OnGatherComplete()
        {
            Vector3 spawnPosition = PlayerController.instance.transform.position + transform.up * 0.5f + transform.forward * 0.2f;
            Instantiate(gatherData.dropItem, spawnPosition, Quaternion.identity);
            Debug.Log($"{gatherData.itemName} 채집 완료!");
        }

        public void StartGathering(float gatherTime)
        {
            PlayerController.instance.isGathering = true;
            StartCoroutine(UpdateGatherUI(gatherTime));
        }

        private IEnumerator UpdateGatherUI(float gatherTime)
        {
            float elapsedTime = 0f;

            while (elapsedTime < gatherTime)
            {
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            PlayerController.instance.isGathering = false;
        }

        public void CancelGathering()
        {
            StopAllCoroutines();
            PlayerController.instance.isGathering = false;
        }
    }
}