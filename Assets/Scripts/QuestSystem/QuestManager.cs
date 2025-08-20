using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    public class QuestManager : MonoBehaviour
    {
        // List로 퀘스트 상태 관리
        public List<QuestStatus> questStatuses = new List<QuestStatus>();

        public RandomAudioPlayer questAudioPlayer;

        // 싱글톤 패턴
        private static QuestManager _instance;
        public static QuestManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("QuestManager");
                    _instance = go.AddComponent<QuestManager>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        private void Start()
        {
            questAudioPlayer = GetComponent<RandomAudioPlayer>();
        }

        // 퀘스트 상태 가져오기
        public QuestStatus GetQuestStatus(string questID)
        {
            // 리스트에서 퀘스트 ID로 상태 찾기
            return questStatuses.Find(q => q.questID == questID);
        }

        // 퀘스트 시작
        public void StartQuest(string questID)
        {
            QuestStatus status = GetQuestStatus(questID);

            if (status == null)
            {
                // 새 상태 생성 및 리스트에 추가
                status = new QuestStatus(questID);
                questStatuses.Add(status);
            }

            // 퀘스트 상태가 이미 완료된 상태라면 다시 시작하지 않도록 처리
            if (status.state == QuestStatus.QuestState.Completed || status.state == QuestStatus.QuestState.Rewarded)
            {
                Debug.Log($"퀘스트 {questID}는 이미 완료되었으므로 다시 시작할 수 없습니다.");
                return;
            }

            status.state = QuestStatus.QuestState.InProgress;
            Debug.Log($"퀘스트 시작: {questID}");
        }

        // 퀘스트 진행 상태 업데이트
        public void UpdateQuestProgress(string questID, int amount = 1)
        {
            QuestStatus status = GetQuestStatus(questID);

            if (status != null && status.state == QuestStatus.QuestState.InProgress)
            {
                status.currentAmount += amount;
                Debug.Log($"퀘스트 진행 업데이트: {questID}, 현재 수량: {status.currentAmount}");
            }
        }

        // 퀘스트 완료
        public void CompleteQuest(string questID)
        {
            QuestStatus status = GetQuestStatus(questID);

            if (status != null && status.state == QuestStatus.QuestState.InProgress)
            {
                QuestAudioPlay();
                status.state = QuestStatus.QuestState.Rewarded;
                Debug.Log($"퀘스트 완료: {questID}");
            }
        }

        // 퀘스트 진행 중인지 확인
        public bool IsQuestInProgress(string questID)
        {
            QuestStatus status = GetQuestStatus(questID);
            return status != null && status.state == QuestStatus.QuestState.InProgress;
        }

        // 퀘스트 완료됐는지 확인
        public bool IsQuestCompleted(string questID)
        {
            QuestStatus status = GetQuestStatus(questID);
            return status != null &&
                  (status.state == QuestStatus.QuestState.Completed ||
                   status.state == QuestStatus.QuestState.Rewarded);
        }

        // 모든 진행 중인 퀘스트 가져오기
        public List<QuestStatus> GetAllInProgressQuests()
        {
            return questStatuses.FindAll(q => q.state == QuestStatus.QuestState.InProgress);
        }

        // 모든 완료된 퀘스트 가져오기
        public List<QuestStatus> GetAllCompletedQuests()
        {
            return questStatuses.FindAll(q =>
                q.state == QuestStatus.QuestState.Completed ||
                q.state == QuestStatus.QuestState.Rewarded);
        }

        // 퀘스트 삭제 (포기)
        public bool AbandonQuest(string questID)
        {
            QuestStatus status = GetQuestStatus(questID);
            if (status != null)
            {
                questStatuses.Remove(status);
                Debug.Log($"퀘스트 포기: {questID}");
                return true;
            }
            return false;
        }

        // 퀘스트 리스트에서 완료되거나 보상 받은 퀘스트는 제외
        public List<QuestData> GetAvailableQuests()
        {
            List<QuestData> availableQuests = new List<QuestData>();

            foreach (QuestData quest in availableQuests)
            {
                QuestStatus status = GetQuestStatus(quest.questID);
                if (status == null || status.state == QuestStatus.QuestState.NotStarted ||
                    status.state == QuestStatus.QuestState.InProgress)
                {
                    availableQuests.Add(quest);
                }
            }

            return availableQuests;
        }

        public void UpdateQuestProgressForItemRemoval(string itemName, int amount)
        {
            foreach (QuestStatus quest in questStatuses)
            {
                if (quest.state == QuestStatus.QuestState.InProgress)
                {
                    QuestData questData = Resources.Load<QuestData>($"QuestData/{quest.questID}");
                    if (questData != null && questData.targetID == itemName)
                    {
                        quest.currentAmount = Mathf.Max(0, quest.currentAmount - amount);
                        Debug.Log($"[퀘스트] {itemName} 판매 감지: {quest.questID} 진행도 {quest.currentAmount}/{questData.requiredAmount}");
                    }
                }
            }
        }

        public void QuestAudioPlay()
        {
            questAudioPlayer?.PlayRandomClip();
        }
    }
}