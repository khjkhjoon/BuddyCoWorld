using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    [System.Serializable]
    public class QuestStatus
    {
        public string questID;      // 퀘스트 ID
        public QuestState state;    // 퀘스트 상태
        public int currentAmount;   // 현재 진행 수량

        public enum QuestState
        {
            NotStarted,   // 시작되지 않음
            InProgress,   // 진행 중
            Completed,    // 완료됨
            Rewarded      // 보상 받음
        }

        // 생성자
        public QuestStatus(string id)
        {
            questID = id;
            state = QuestState.NotStarted;
            currentAmount = 0;
        }
    }
}