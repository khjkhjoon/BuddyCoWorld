using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Buddyco
{
    public class QuestUIManager : MonoBehaviour
    {
        // UI 요소 연결
        public TMP_Text inProgressQuestText;  // 진행 중인 퀘스트를 표시할 텍스트

        // 퀘스트 패널 UI 업데이트
        private void UpdateUI()
        {
            // 퀘스트 목록 업데이트
            UpdateQuestList();

            // 진행 중인 퀘스트 업데이트
            UpdateInProgressQuests();
        }

        // 퀘스트 목록 업데이트
        private void UpdateQuestList()
        {
            // 모든 퀘스트를 가져와서 리스트에 표시
            List<QuestStatus> allQuests = QuestManager.Instance.questStatuses;
        }

        // 진행 중인 퀘스트 업데이트
        private void UpdateInProgressQuests()
        {
            // 진행 중인 퀘스트 리스트 가져오기
            List<QuestStatus> inProgressQuests = QuestManager.Instance.GetAllInProgressQuests();

            // 텍스트를 초기화
            inProgressQuestText.text = string.Empty;

            foreach (QuestStatus questStatus in inProgressQuests)
            {
                // QuestData를 가져와서 목표 수량을 참조
                QuestData questData = Resources.Load<QuestData>("QuestData/" + questStatus.questID);
                if (questData != null)
                {
                    // 퀘스트 정보 추가
                    inProgressQuestText.text += $"{questData.questName}\n({questData.targetID} {questStatus.currentAmount}/{questData.requiredAmount})\n";
                }
                else
                {
                    Debug.LogWarning($"QuestData not found for {questStatus.questID}");
                }
            }
        }

        // UI 갱신 주기
        private void Update()
        {
            // 퀘스트 패널을 매 프레임 갱신
            UpdateUI();
        }
    }
}