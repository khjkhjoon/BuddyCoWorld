using UnityEngine;

namespace Buddyco
{
    public class ItemPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemData item; // 줍는 아이템 데이터
        [SerializeField] private int amount = 1; // 기본 개수

        public void Interact()
        {
            InventoryManager inventory = FindFirstObjectByType<InventoryManager>();

            if (inventory != null && inventory.AddItem(item, amount))
            {
                Debug.Log($"Picked up {item.itemName} x {amount}");
                Destroy(gameObject); // 아이템 오브젝트 삭제
            }

            SimulateItemPickup(); // 퀘스트 아이템 픽업
        }

        public string GetItemName()
        {
            return item != null ? item.itemName : "알 수 없는 아이템";
        }

        // 퀘스트 아이템 픽업
        private void SimulateItemPickup()
        {
            QuestManager questManager = QuestManager.Instance;

            // 모든 진행 중인 퀘스트 중 이 아이템과 관련된 퀘스트 업데이트
            foreach (QuestData quest in Resources.FindObjectsOfTypeAll<QuestData>())
            {
                // 퀘스트가 진행 중이고, quest.targetID가 아이템의 itemName과 일치하면 진행도를 업데이트
                if (questManager.IsQuestInProgress(quest.questID) && quest.targetID == item.itemName)
                {
                    questManager.UpdateQuestProgress(quest.questID, 1);
                    Debug.Log($"아이템 '{item.itemName}'를 수집했습니다. 퀘스트 '{quest.questName}'에 적용됩니다.");
                }
            }
        }
    }
}