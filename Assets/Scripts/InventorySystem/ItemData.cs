using UnityEngine;

namespace Buddyco
{
    public enum ItemType
    {
        Consumable,  // 먹을 수 있는 아이템 (포션, 음식 등)
        Other // 기타 아이템 (퀘스트 아이템 등)
    }

    [CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
    public class ItemData : ScriptableObject
    {
        public string itemName;       // 아이템 이름
        public string description;    // 아이템 설명
        public Sprite icon;           // 아이템 아이콘
        public int price;             // 아이템 가격
        public bool isStackable;      // 중첩 가능 여부
        public int maxStackAmount;    // 최대 중첩 수량
        public ItemType itemType;
        public int healAmount; // 회복량

        public virtual void Use()
        {
            Debug.Log($"{itemName}을(를) 사용하여 {healAmount} 체력을 회복합니다.");

            // 플레이어 체력 회복
            PlayerController.instance.health += healAmount;
        }
    }
}