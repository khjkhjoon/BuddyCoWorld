using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    public class ShopManager : MonoBehaviour
    {
        public static ShopManager instance;

        public ShopUIManager shopUIManager;

        [SerializeField] private MapManager mapManager;
        private GameObject goblin;
        private RandomAudioPlayer buyPlayer;
        private RandomAudioPlayer sellPlayer;

        [SerializeField] private List<ItemData> itemsForSale = new List<ItemData>();
        private InventoryManager inventoryManager;

        // 구매한 아이템 기록
        public HashSet<string> purchasedUniqueItems = new HashSet<string>();

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {   
            inventoryManager = FindFirstObjectByType<InventoryManager>();
            shopUIManager = FindFirstObjectByType<ShopUIManager>();
        }

        private void Update()
        {
            if (mapManager.currentIsland == MapManager.MapType.Snow)
            {
                goblin = GameObject.Find("Goblin");
                Transform audioSources = goblin?.transform.Find("AudioSources");
                buyPlayer = audioSources.GetChild(0).GetComponent<RandomAudioPlayer>();
                sellPlayer = audioSources.GetChild(1).GetComponent<RandomAudioPlayer>();
            }
        }

        public bool BuyItem(string itemName)
        {
            ItemData itemToBuy = itemsForSale.Find(item => item.itemName == itemName);
            if (itemToBuy == null)
            {
                Debug.LogError($"구매할 아이템을 찾을 수 없습니다: {itemName}");
                return false;
            }

            // 손난로/얼음팩 중복 구매 체크
            if (IsUniqueItem(itemName) && purchasedUniqueItems.Contains(itemName))
            {
                Debug.Log($"{itemName}은(는) 이미 구매한 아이템입니다!");
                return false;
            }

            // 코인 확인
            if (PlayerController.instance.coin < itemToBuy.price)
            {
                Debug.Log("금화가 부족합니다!");
                return false;
            }

            // 인벤토리 공간 확인
            if (!inventoryManager.CanAddItem(itemToBuy))
            {
                Debug.Log("인벤토리가 가득 찼습니다!");
                return false;
            }

            // 구매 처리
            PlayerController.instance.coin -= itemToBuy.price;
            inventoryManager.AddItem(itemToBuy);
            BuyPlayAudio(); // 구매 사운드

            // 손난로/얼음팩 구매 기록
            if (IsUniqueItem(itemName))
            {
                purchasedUniqueItems.Add(itemName);
                shopUIManager.UpdateUniqueItemButton(itemName, false);
            }

            Debug.Log($"{itemToBuy.itemName}을(를) 구매했습니다! (잔여 코인: {PlayerController.instance.coin}G)");
            return true;
        }

        private bool IsUniqueItem(string itemName)
        {
            return itemName == "손난로" || itemName == "얼음팩";
        }

        public void SellItem(ItemData item)
        {
            if (item == null) return;

            if (IsSellableItem(item.itemName) && inventoryManager.HasItem(item.itemName, 1))
            {
                PlayerController.instance.coin += item.price;
                inventoryManager.RemoveItem(item, 1);
                shopUIManager.UpdateSellItems();
                shopUIManager.UpdateCoinUI();
                SellPlayAudio(); // 판매 사운드
                // 퀘스트 업데이트는 ShopItemSlot에서 처리
            }
        }

        public bool IsSellableItem(string itemName)
        {
            // 판매 가능한 아이템 목록
            return itemName == "고기" || itemName == "생선" || itemName == "사과" || itemName == "토마토";
        }

        public List<ItemData> GetShopItems()
        {
            return itemsForSale;
        }

        public List<ItemData> GetPlayerSellableItems()
        {
            return inventoryManager.GetAllItems();
        }

        public void AddItemToShop(ItemData item)
        {
            if (!itemsForSale.Contains(item))
            {
                itemsForSale.Add(item);
            }
        }

        // 게임 시작 시 이미 구매한 아이템 복원 (세이브 데이터용)
        public void RestorePurchasedItems(List<string> purchasedItems)
        {
            foreach (var item in purchasedItems)
            {
                if (IsUniqueItem(item))
                {
                    purchasedUniqueItems.Add(item);
                    shopUIManager.UpdateUniqueItemButton(item, false);
                }
            }
        }

        public ItemData GetItemData(string itemName)
        {
            // 판매 가능한 아이템도 포함하여 찾기
            ItemData item = itemsForSale.Find(i => i.itemName == itemName);
            if (item == null)
            {
                // 인벤토리에서 판매 가능한 아이템 찾기
                var inventoryItems = inventoryManager.GetAllItems();
                item = inventoryItems.Find(i => i.itemName == itemName);
            }
            return item;
        }

        private void BuyPlayAudio()
        {
            buyPlayer?.PlayRandomClip();
        }
        private void SellPlayAudio()
        {
            sellPlayer?.PlayRandomClip();
        }
    }
}