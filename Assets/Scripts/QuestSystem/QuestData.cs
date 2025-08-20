using UnityEngine;

namespace Buddyco
{
    [CreateAssetMenu(fileName = "New Quest", menuName = "Quest System/Quest")]
    public class QuestData : ScriptableObject
    {
        [Header("기본 정보")]
        public string questID;                 // 퀘스트 고유 ID
        public string questName;               // 퀘스트 이름
        [TextArea(3, 10)]
        public string questDescription;        // 퀘스트 설명

        [Header("NPC 정보")]
        public string questGiverID;            // 퀘스트 제공 NPC ID
        public string questReceiverID;         // 퀘스트 완료 NPC ID (같을 수도 있음)

        [Header("대화 내용")]
        [TextArea(2, 5)]
        public string questStartDialogue;      // 퀘스트 시작 대화
        [TextArea(2, 5)]
        public string questInProgressDialogue; // 퀘스트 진행 중 대화
        [TextArea(2, 5)]
        public string questCompletedDialogue;  // 퀘스트 완료 대화

        [Header("목표")]
        public string targetID;                // 대상 ID (아이템, NPC 등)
        public int requiredAmount;         // 필요한 수량

        [Header("보상")]
        public int friendReward;

        public string GetFormattedQuestStartDialogue(string itemName, int questCount)
        {
            return string.Format(questStartDialogue, itemName, questCount);
        }
    }

}