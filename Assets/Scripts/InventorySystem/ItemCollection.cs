
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    [CreateAssetMenu(fileName = "New Item Collection", menuName = "Inventory/Collection")]
    public class ItemCollection : ScriptableObject
    {
        public List<ItemData> items = new List<ItemData>();

        // ID로 아이템 찾기
        public ItemData GetItem(int id)
        {
            if (id >= 0 && id < items.Count)
            {
                return items[id];
            }
            return null;
        }

        // 이름으로 아이템 찾기
        public ItemData GetItem(string itemName)
        {
            return items.Find(item => item.itemName == itemName);
        }
    }
}