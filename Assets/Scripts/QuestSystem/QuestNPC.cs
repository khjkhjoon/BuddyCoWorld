using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Buddyco
{
    public class QuestNPC : MonoBehaviour
    {
        private FarmManager farmManager;
        private InventoryManager inventoryManager;
        private NPCController npcController;
        private UnitData npc;
        private PlayerController playerController;

        [Header("NPC 정보")]
        public string npcID;

        [Header("퀘스트")]
        public QuestData availableQuest;

        [Header("퀘스트 마크")]
        [SerializeField] private GameObject questAcceptableMark;
        [SerializeField] private GameObject questProgressMark;
        [SerializeField] private GameObject questCompleteMark;

        [Header("UI 요소")]
        private GameObject dialoguePanel;
        private GameObject questChoice;
        private TMP_Text questText;
        private Button acceptButton;
        private Button completeButton;
        private Button closeButton;

        private QuestManager questManager;

        private bool lastAcceptableState;
        private bool lastProgressState;
        private bool lastCompleteState;

        private void Start()
        {   
            // 참조
            npcController = this.GetComponent<NPCController>();
            npc = npcController.npcUnitData;
            npcID = npc.unitName;
            playerController = FindAnyObjectByType<PlayerController>();

            farmManager = FindFirstObjectByType<FarmManager>();
            inventoryManager = FindFirstObjectByType<InventoryManager>();

            questManager = QuestManager.Instance;

            dialoguePanel = UIManager.instance.dialoguePanel;
            questText = UIManager.instance.questText;
            questChoice = UIManager.instance.dialogueQuestChoice;
            acceptButton = UIManager.instance.dialogueQuestAcceptButton;
            completeButton = UIManager.instance.dialogueQuestCompleteButton;
            closeButton = UIManager.instance.dialogueQuestRefuseButton;

            // UI 초기화
            if (dialoguePanel) dialoguePanel.SetActive(false);
            questChoice.SetActive(false);
        }

        private void Update()
        {
            if (questManager == null || availableQuest == null) return;

            bool acceptableState = false;
            bool progressState = false;
            bool completeState = false;

            QuestStatus status = questManager.GetQuestStatus(availableQuest.questID);

            if (status == null || status.state == QuestStatus.QuestState.NotStarted)
            {
                // 퀘스트를 시작할 수 있는 경우
                if (availableQuest.questGiverID == npcID && CheckSamePropensity())
                {
                    acceptableState = true;
                }
            }
            else if (status.state == QuestStatus.QuestState.InProgress)
            {
                // 퀘스트 진행 중
                progressState = true;

                // 퀘스트 목표를 달성했고 완료 가능한 경우
                if (status.currentAmount >= availableQuest.requiredAmount && availableQuest.questReceiverID == npcID)
                {
                    progressState = false;
                    completeState = true;
                }
            }

            // 변경된 경우에만 SetActive 호출
            if (acceptableState != lastAcceptableState)
            {
                questAcceptableMark.SetActive(acceptableState);
                lastAcceptableState = acceptableState;
            }

            if (progressState != lastProgressState)
            {
                questProgressMark.SetActive(progressState);
                lastProgressState = progressState;
            }

            if (completeState != lastCompleteState)
            {
                questCompleteMark.SetActive(completeState);
                lastCompleteState = completeState;
            }
        }

        // 같은 성향인지 확인
        private bool CheckSamePropensity()
        {
            if ((playerController.isGood && npc.unitPropensity > 0)
                || (!playerController.isGood && npc.unitPropensity < 0))
            { return true; } else { return false; }
        }

        // 퀘스트 대화 버튼 리스너 설정
        private void SetupButtons()
        {
            // 버튼 상태 초기화
            acceptButton.gameObject.SetActive(false);
            completeButton.gameObject.SetActive(false);
            closeButton.gameObject.SetActive(false);
            // 리스너 제거
            acceptButton.onClick.RemoveAllListeners();
            completeButton.onClick.RemoveAllListeners();
            closeButton.onClick.RemoveAllListeners();

            // 현재 NPC 등록
            UIManager.instance.currentQuestNPC = this;

            // 퀘스트 상태 확인
            if (availableQuest == null) return;
            QuestStatus status = questManager.GetQuestStatus(availableQuest.questID);

            // 수락 버튼 활성화 및 리스너 추가
            if (acceptButton && availableQuest.questGiverID == npcID && (status == null || status.state == QuestStatus.QuestState.NotStarted))
            {
                acceptButton.gameObject.SetActive(true);
                acceptButton.onClick.AddListener(() => {
                    AcceptQuest();
                });
            }

            // 완료 버튼 활성화 및 리스너 추가
            if (completeButton && availableQuest.questReceiverID == npcID &&
                status != null && status.state == QuestStatus.QuestState.InProgress &&
                status.currentAmount >= availableQuest.requiredAmount)
            {
                completeButton.gameObject.SetActive(true);
                completeButton.onClick.AddListener(() => {
                    // 현재 NPC의 퀘스트가 맞는지 확인 후 퀘스트 완료
                    if (availableQuest.questReceiverID == npcID)
                    {
                        CompleteQuest();
                        HideDialogue();

                        // NPC가 활성화되어 있는 경우에만 코루틴 실행
                        if (gameObject.activeSelf)
                        {
                            StartCoroutine(CheckAndRemoveNPC());
                        }
                    }
                });
            }

            // 닫기 버튼 활성화 및 리스너 추가
            closeButton?.gameObject.SetActive(true);
            closeButton?.onClick.AddListener(() => {
                UIManager.instance.currentQuestNPC = null;
                HideDialogue();
            });
        }

        // 대화창 표시
        public void ShowDialogue()
        {
            if (!dialoguePanel) return;

            // 플레이어 상태 설정
            PlayerController.instance.isTalk = true;
            
            // 카메라 포커싱
            if (PlayerController.instance.cameraSettings != null)
            {
                PlayerController.instance.cameraSettings.FocusOnTarget(transform);
            }

            // 대화창 표시
            dialoguePanel.SetActive(true);
            questChoice.SetActive(true);

            // NPC 대화 및 퀘스트 상태 확인
            UpdateDialogueContent();
            
            // 해당 NPC에 맞는 버튼만 설정
            SetupButtons(); // 대화 내용이 갱신된 후 버튼 설정

            UIManager.instance.UIDeActivate(); // UI 비활성화
            GameManager.instance.ShowCursorFunction(); // 마우스 비활성화
        }

        // 대화창 숨기기
        private void HideDialogue()
        {
            if (UIManager.instance.currentQuestNPC != this)
                return;

            // 플레이어 상태 원복
            PlayerController.instance.isTalk = false;
            PlayerController.instance.SetInputBlock(false);
            
            // 카메라 포커싱 해제
            if (PlayerController.instance.cameraSettings != null)
            {
                PlayerController.instance.cameraSettings.ResetCamera();
            }

            dialoguePanel.SetActive(false);
            questChoice.SetActive(false);

            // 버튼 리스너 제거
            acceptButton.onClick.RemoveAllListeners();
            completeButton.onClick.RemoveAllListeners();
            closeButton.onClick.RemoveAllListeners();

            UIManager.instance.UIActivate(); // UI 활성화
            GameManager.instance.HideCursorFunction(); // 마우스 활성화
        }

        // 대화 내용 업데이트
        private void UpdateDialogueContent()
        {
            if (questText == null || availableQuest == null) return;

            // 버튼 상태 초기화
            if (acceptButton) acceptButton.gameObject.SetActive(false);
            if (completeButton) completeButton.gameObject.SetActive(false);

            QuestStatus status = questManager.GetQuestStatus(availableQuest.questID);

            // 퀘스트 상태에 따른 대화 내용 설정
            if (status == null || status.state == QuestStatus.QuestState.NotStarted)
            {
                // 퀘스트 시작 가능
                if (availableQuest.questGiverID == npcID)
                {
                    questText.text = availableQuest.GetFormattedQuestStartDialogue(availableQuest.targetID, availableQuest.requiredAmount);
                    if (acceptButton) acceptButton.gameObject.SetActive(true);
                }
                else
                {
                    questText.text = "스타트 다이얼로그 내용 없음";
                }
            }
            else if (status.state == QuestStatus.QuestState.InProgress)
            {
                // 퀘스트 진행 중
                if (status.currentAmount >= availableQuest.requiredAmount && availableQuest.questReceiverID == npcID)
                {
                    // 완료 가능
                    questText.text = availableQuest.questCompletedDialogue;
                    if (completeButton) completeButton.gameObject.SetActive(true);
                }
                else
                {
                    // 아직 진행 중
                    questText.text = availableQuest.questInProgressDialogue + $"\n진행 상황: {status.currentAmount}/{availableQuest.requiredAmount}";
                }
            }
            else if (status.state == QuestStatus.QuestState.Completed ||
                    status.state == QuestStatus.QuestState.Rewarded)
            {
                // 이미 완료됨
                questText.text = availableQuest.questCompletedDialogue;
            }
        }
        
        // 퀘스트 수락
        private void AcceptQuest()
        {
            if (availableQuest == null || questManager == null || inventoryManager == null) return;

            if(farmManager.IsFarmSlotFull())
            {
                questText.text = "농장이 가득 차있습니다! 농장 한칸을 비워주세요.";
                return; // 이미 농장이 가득 차있으면 새로운 퀘스트를 수락하지 않음
            }

            questManager.StartQuest(availableQuest.questID);

            // 인벤토리에 퀘스트 목표 아이템이 있는 경우, 진행도 즉시 반영
            int currentItemCount = inventoryManager.GetItemCount(availableQuest.targetID);
            if (currentItemCount > 0)
            {
                questManager.UpdateQuestProgress(availableQuest.questID, currentItemCount);
            }

            UpdateDialogueContent(); // UI 업데이트
        }

        // 퀘스트 완료
        private void CompleteQuest()
        {
            if (availableQuest == null || questManager == null || inventoryManager == null) return;

            // 현재 NPC의 퀘스트만 처리하도록 수정
            if (availableQuest.questReceiverID != npcID) return;

            // 퀘스트 목표 아이템 제거
            ItemData targetItem = inventoryManager.itemCollection.GetItem(availableQuest.targetID);
            if (targetItem != null)
            {
                inventoryManager.RemoveItem(targetItem, availableQuest.requiredAmount);
            }

            // 퀘스트 상태 확인
            QuestStatus status = questManager.GetQuestStatus(availableQuest.questID);

            if (status != null && status.state == QuestStatus.QuestState.InProgress &&
                status.currentAmount >= availableQuest.requiredAmount &&
                availableQuest.questReceiverID == npcID)
            {
                // 퀘스트 완료 처리
                questManager.CompleteQuest(availableQuest.questID);

                // 플레이어 명성 증가
                PlayerController.instance.GetUnitData().unitPropensity += 3;

                // 보상 메시지 표시
                questText.text = $"보상으로 {npc.unitName}이(가) 농장에 들어왔습니다!";

                // 버튼 상태 업데이트
                if (completeButton) completeButton.gameObject.SetActive(false);

                // 친구 보상 지급
                if (farmManager != null && farmManager.farmCollection != null && farmManager.farmCollection.friends.Count > 0)
                {
                    FarmData addFriend = farmManager.farmCollection.friends[availableQuest.friendReward];

                    Debug.Log($"불러온 친구: {addFriend.friendName}");

                    // 항상 하이라키 순서대로 비어 있는 첫 번째 슬롯을 찾기
                    foreach (var slot in FarmSlot.allSlots)
                    {
                        if (slot.IsEmpty()) // 첫 번째 비어있는 슬롯을 찾으면 즉시 추가
                        {
                            slot.SetFriend(addFriend);
                            slot.UpdateUI(); // UI 강제 갱신
                            Debug.Log($"친구 {addFriend.friendName}이(가) {slot.gameObject.name} 슬롯에 추가됨");
                            return;
                        }
                    }

                    Debug.Log("슬롯이 가득 차서 친구를 추가할 수 없습니다.");
                }
                else
                {
                    Debug.Log("불러올 친구가 없습니다.");
                }

                UpdateDialogueContent(); // 퀘스트 완료 후 대화 내용 갱신
            }
            else
            {
                // 퀘스트 완료 조건을 만족하지 않음
                questText.text = "퀘스트 완료 조건을 충족하지 못했습니다!";
            }
        }

        // 코루틴 NPC 삭제
        private IEnumerator CheckAndRemoveNPC()
        {
            yield return new WaitForEndOfFrame(); // 다음 프레임까지 기다림

            gameObject.SetActive(false); // 해당 NPC만 삭제
        }

    }
}