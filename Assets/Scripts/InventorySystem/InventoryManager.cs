using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    public class InventoryManager : MonoBehaviour
    {
        public ItemCollection itemCollection;
        [SerializeField] private List<InventorySlot> slots = new List<InventorySlot>();

        public Dictionary<ItemData, int> items = new Dictionary<ItemData, int>();

        // 시작할 때 슬롯 초기화
        private void Start()
        {
            ClearAllSlots();
        }

        // 아이템 추가
        public bool AddItem(ItemData item, int amount = 1)
        {
            if (item == null) return false;

            // 이미 가지고 있는 아이템이고 중첩 가능한 경우
            if (items.ContainsKey(item) && item.isStackable)
            {
                items[item] += amount;
            }
            // 새 아이템 추가
            else
            {
                // 빈 슬롯이 있는지 확인
                if (GetEmptySlotCount() <= 0) return false;

                items[item] = amount;
            }

            // UI 업데이트
            UpdateUI();
            return true;
        }

        // 아이템 한 개만 제거
        public bool RemoveItem(ItemData item, int amount = 1)
        {
            if (item == null || !items.ContainsKey(item)) return false;

            if (items[item] > amount)
            {
                items[item] -= amount; // 한 개만 감소
            }
            else
            {
                items.Remove(item); // 개수가 0이 되면 제거
            }

            UpdateUI();
            return true;
        }

        // 아이템 개수 업데이트 (버리기 기능에 사용)
        public void UpdateItemQuantity(ItemData item, int newQuantity)
        {
            if (items.ContainsKey(item))
            {
                if (newQuantity > 0)
                {
                    items[item] = newQuantity;
                }
                else
                {
                    items.Remove(item); // 개수가 0이면 제거
                }
                UpdateUI();
            }
        }

        // 빈 슬롯 개수 확인
        private int GetEmptySlotCount()
        {
            return slots.Count - items.Count;
        }

        // 모든 슬롯 초기화
        public void ClearAllSlots()
        {
            foreach (InventorySlot slot in slots)
            {
                slot.ClearSlot();
            }
        }

        public void ClearInventory()
        {
            items.Clear(); // 아이템 딕셔너리 초기화
            UpdateUI(); // UI 갱신
        }

        // UI 업데이트 개선
        private void UpdateUI()
        {
            ClearAllSlots();

            int i = 0;
            foreach (KeyValuePair<ItemData, int> item in items)
            {
                if (i < slots.Count)
                {
                    slots[i].SetItem(item.Key, item.Value);
                    i++;
                }
                else
                {
                    break; // 슬롯 개수 초과 방지
                }
            }
        }

        // 이름으로 아이템 추가 (에디터 테스트용)
        public void AddItemByName(string itemName)
        {
            ItemData item = itemCollection.GetItem(itemName);
            if (item != null)
            {
                AddItem(item);
            }
        }

        // 아이템 사용
        public bool UseItem(ItemData item)
        {
            if (item == null || !items.ContainsKey(item))
            {
                Debug.Log("아이템이 없습니다!");
                return false;
            }

            item.Use(); // 아이템 사용
            RemoveItem(item, 1); // 한 개만 사용

            UpdateUI(); // UI 갱신
            return true;
        }

        // 특정 아이템이 필요한 개수만큼 있는지 확인하는 함수
        public bool HasItem(string itemID, int amount)
        {
            ItemData item = itemCollection.GetItem(itemID);
            if (item == null) return false;

            return items.ContainsKey(item) && items[item] >= amount;
        }

        // 특정 아이템의 현재 개수를 반환하는 함수
        public int GetItemCount(string itemID)
        {
            ItemData item = itemCollection.GetItem(itemID);
            if (item == null || !items.ContainsKey(item)) return 0;

            return items[item];
        }

        public List<ItemData> GetAllItems()
        {
            return new List<ItemData>(items.Keys);
        }

        public bool CanAddItem(ItemData item)
        {
            if (item == null) return false;

            // 중첩 가능한 아이템이고 이미 가지고 있는 경우
            if (item.isStackable && items.ContainsKey(item))
            {
                return true;
            }

            // 빈 슬롯 확인
            return GetEmptySlotCount() > 0;
        }

    }
}