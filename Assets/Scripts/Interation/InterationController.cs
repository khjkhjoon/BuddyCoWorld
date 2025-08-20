using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Buddyco
{
    public class InterationController : MonoBehaviour
    {
        private float interactionDistance = 3f; // 상호작용 가능한 거리
        
        private GameObject currentInteractableObject;

        private TMP_Text interactionHintText; // 상호작용 힌트
        private TMP_Text interactableNameText; // 상호작용 이름


        // 플레이어 모델의 높이
        [SerializeField] private float playerHeight = 1.6f; // 플레이어 높이
        [SerializeField] private float headHeight = 1.6f;   // 머리 위치 높이
        [SerializeField] private float footHeight = 0.2f;   // 발 위치 높이

        void Start()
        {
            interactionHintText = UIManager.instance.interactionHintText;
            interactableNameText = UIManager.instance.interactableNameText;
        }

        void Update()
        {
            DetectInteractableObject(); // 상호작용 가능한 객체 감지

            if (Input.GetKeyDown(KeyCode.F))
            {
                Interact();
            }
        }

        void DetectInteractableObject() // 상호작용 가능한 객체 감지
        {
            // 주변에 전투 중 NPC가 있으면 모든 상호작용 차단
            Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, interactionDistance);
            foreach (var col in nearbyColliders)
            {
                var npc = col.GetComponent<NPCController>();
                if (npc != null && npc.IsInCombat())
                {
                    ClearCurrentInteractableObject();
                    return;
                }
            }

            Vector3[] rayOrigins = {
                transform.position + Vector3.up * (playerHeight / 2f), // 중앙
                transform.position + Vector3.up * headHeight,         // 머리 위치
                transform.position + Vector3.up * footHeight          // 발 위치
            };

            List<RaycastHit> allHits = new List<RaycastHit>();

            // 각 레이캐스트 원점을 기준으로 Raycast 수행
            foreach (var origin in rayOrigins)
            {
                RaycastHit[] hits = Physics.RaycastAll(origin, transform.forward, interactionDistance);
                allHits.AddRange(hits);
            }

            // 가까운 거리 순으로 정렬
            allHits.Sort((a, b) => a.distance.CompareTo(b.distance));

            // 상호작용 가능한 객체 찾기
            foreach (var hit in allHits)
            {
                var interactable = hit.collider.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    // 중복된 오브젝트일 경우 설정 스킵
                    if (currentInteractableObject == hit.collider.gameObject) { return; }                        

                    SetCurrentInteractableObject(hit.collider.gameObject);
                    return; // 첫 번째 상호작용 가능한 객체를 감지하면 종료
                }
            }

            ClearCurrentInteractableObject(); // 상호작용 가능한 객체가 없으면 텍스트 숨기기
        }

        // 상호작용 가능한 객체를 설정
        void SetCurrentInteractableObject(GameObject interactableObject)
        {
            if(PlayerController.instance.isTalk) return;

            currentInteractableObject = interactableObject;
            interactionHintText.gameObject.SetActive(true); // 상호작용 힌트 활성화
            interactableNameText.gameObject.SetActive(true); // 상호작용 이름 활성화
            interactionHintText.text = "상호작용 F키";

            NPCPrompt prompt = interactableObject.GetComponent<NPCPrompt>();
            if (prompt != null)
            {
                UIManager.instance.ActivateInput(prompt); // 현재 상호작용 중인 NPC만 등록
            }

            // IInteractable이 캐스팅 가능하면, 이름을 가져와서 출력
            IInteractable interactable = interactableObject.GetComponent<IInteractable>();
            if (interactable is NPCDialogue dialogue)
            {
                interactableNameText.text = dialogue.npc.unitName; // NPC 이름 표시
            }
            else if (interactable is ItemPickup itemPickup) // 아이템 이름 표시
            {
                interactableNameText.text = itemPickup.GetItemName();
            }
            else if (interactable is MapChoice) // 맵 선택 오브젝트 이름 표시
            {
                interactableNameText.text = "방향키";
            }
            else if (interactable is BossDialogue bossDialogue) // Boss 이름 표시
            {
                interactableNameText.text = bossDialogue.bossName;
            }
            else if (interactable is ShopNPC shopNPC) // 상인 표시
            {
                interactableNameText.text = shopNPC.GetNPCName();
            }
            else if (interactable is Gatherable gatherable) // 상호작용 이름 표시
            {
                interactableNameText.text = gatherable.GetName();
            }
        }

        void ClearCurrentInteractableObject() // 상호작용 가능한 객체를 초기화
        {
            currentInteractableObject = null;
            interactionHintText.gameObject.SetActive(false); // 상호작용 힌트 비활성화
            interactableNameText.gameObject.SetActive(false); // 상호작용 이름 비활성화
            UIManager.instance.MapChoiceDeActivate(); // 맵 선택지 비활성화
        }

        // 기즈모 레이캐스트 범위
        private void OnDrawGizmos()
        {
            Vector3[] rayOrigins = {
                transform.position + Vector3.up * (playerHeight / 2f), // 중앙
                transform.position + Vector3.up * headHeight,          // 머리 위치
                transform.position + Vector3.up * footHeight           // 발 위치
            };

            Gizmos.color = Color.green;

            // 각 레이캐스트 원점에서 방향을 시각적으로 표시
            foreach (var origin in rayOrigins)
            {
                Gizmos.DrawLine(origin, origin + transform.forward * interactionDistance);
            }
        }

        // 상호작용 실행
        void Interact()
        {
            if (currentInteractableObject != null)
            {
                interactionHintText.gameObject.SetActive(false);
                interactableNameText.gameObject.SetActive(false);

                IInteractable interactable = currentInteractableObject.GetComponent<IInteractable>();
                interactable.Interact();
            }
        }
    }
}