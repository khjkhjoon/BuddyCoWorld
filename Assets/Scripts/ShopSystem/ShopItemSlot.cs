using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Buddyco
{
    public class ShopItemSlot : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TMP_Text itemNameText;
        [SerializeField] private TMP_Text countText;
        [SerializeField] private Button actionButton;

        private ItemData currentItem;
        private bool isBuyMode;
        private InventoryManager inventoryManager;

        private void Awake()
        {
            inventoryManager = FindFirstObjectByType<InventoryManager>();
        }

        public void Setup(ItemData item, bool isBuy)
        {
            currentItem = item;
            isBuyMode = isBuy;

            iconImage.sprite = item.icon;
            itemNameText.text = item.itemName;

            // 판매 모드일 때 아이템 개수 표시
            if (!isBuyMode)
            {
                int itemCount = inventoryManager.GetItemCount(item.itemName);
                countText.text = $"{itemCount}";
            }
            else // 구매 모드일 때는 가격 표시 (원래 기능 유지)
            {
                countText.text = $"{item.price}";
            }
            
            actionButton.onClick.RemoveAllListeners();
            
            if (isBuyMode)
            {
                actionButton.onClick.AddListener(BuyItem);
            }
            else
            {
                actionButton.onClick.AddListener(SellItem);
            }
        }

        public void BuyItem()
        {
            ShopUIManager.instance.ShowBuyConfirm(currentItem);
        }

        public void SellItem()
        {
            ShopUIManager.instance.ShowSellConfirm(currentItem);
        }

    }
}