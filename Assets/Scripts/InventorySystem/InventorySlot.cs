using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Buddyco
{
    public class InventorySlot : MonoBehaviour
    {
        private InventoryManager inventory;

        private PlayerController player_Instance;

        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI itemNameText;
        [SerializeField] private TextMeshProUGUI quantityText;
        private ItemData currentItem;
        private int quantity = 0;

        private Button consumeButton; // 먹기 버튼
        private Button throwButton; // 버리기 버튼

        void Start()
        {
            player_Instance = PlayerController.instance;

            inventory = FindFirstObjectByType<InventoryManager>();
            consumeButton = UIManager.instance.inventoryConsumeButton;
            throwButton = UIManager.instance.inventoryThrowButton;

            consumeButton.onClick.RemoveAllListeners(); // 기존 리스너 제거
            throwButton.onClick.RemoveAllListeners();

            consumeButton.onClick.AddListener(ConfirmEat);
            throwButton.onClick.AddListener(ConfirmThrow);
        }

        public void SetItem(ItemData item, int amount)
        {
            if (item == null)
            {
                Debug.LogError("SetItem() 호출 시 item이 null입니다.");
                return;
            }

            currentItem = item;
            quantity = amount;


            Debug.Log($"SetItem: {currentItem.itemName}, Amount: {quantity}");

            UpdateUI();
        }

        public void ClearSlot()
        {
            currentItem = null;
            quantity = 0;
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (currentItem != null)
            {
                iconImage.gameObject.SetActive(true);
                iconImage.sprite = currentItem.icon;
                itemNameText.text = currentItem.itemName;

                if (currentItem.isStackable && quantity > 1)
                {
                    quantityText.gameObject.SetActive(true);
                    quantityText.text = quantity.ToString();
                }
                else
                {
                    quantityText.gameObject.SetActive(false);
                }
            }
            else
            {
                iconImage.gameObject.SetActive(false);
                itemNameText.text = "";
                quantityText.gameObject.SetActive(false);
            }
        }

        // 클릭하면 아이템 사용
        public void OnSlotClicked()
        {
            if (currentItem != null)
            {
                // Other 타입 아이템은 선택지 표시하지 않음
                if (currentItem.itemType == ItemType.Other)
                {
                    return;
                }
                ShowChoicePanel();
            }
        }

        public void EatItem()
        {
            if (currentItem != null)
            {
                ItemData itemToCheck = currentItem; // 아이템을 임시 변수에 저장
                
                inventory.UseItem(currentItem);
                UIManager.instance.inventoryChoicePanel.SetActive(false);

                UpdateQuestProgressForItem(itemToCheck); // 제거 후에도 참조 가능하도록 전달
            }
        }

        public void ThrowItem()
        {
            if (currentItem == null)
            {
                Debug.LogError("ThrowItem() 호출 시 currentItem이 null입니다.");
                return;
            }

            ItemData itemToCheck = currentItem; // 아이템을 임시 변수에 저장

            if (quantity > 1) 
            {
                quantity--; // 한 개만 감소
                inventory.UpdateItemQuantity(currentItem, quantity);
            }
            else 
            {
                inventory.RemoveItem(currentItem, 1); // 마지막 한 개 제거
            }

            UpdateQuestProgressForItem(itemToCheck);
            UIManager.instance.inventoryChoicePanel.SetActive(false);
        }

        public void ShowChoicePanel()
        {
            UIManager.instance.inventoryChoicePanel.SetActive(true);
            UIManager.instance.inventoryChoiceText.text = $"{currentItem.itemName} 1개를\n어떻게 하시겠습니까?";

            consumeButton.gameObject.SetActive(true);
            throwButton.gameObject.SetActive(true);

            SetButton(consumeButton, "먹기", ConfirmEat);
            SetButton(throwButton, "버리기", ConfirmThrow);
        }

        private void ConfirmEat()
        {
            player_Instance.ItemPlayAudio();

            UIManager.instance.inventoryChoiceText.text = $"{currentItem.itemName} 1개를 먹어\n체력이 {currentItem.healAmount} 회복되었습니다.";

            SetButton(consumeButton, "닫기", EatItem);
            throwButton.gameObject.SetActive(false);
        }

        private void ConfirmThrow()
        {
            UIManager.instance.inventoryChoiceText.text = $"{currentItem.itemName} 1개를 버렸습니다.";

            consumeButton.gameObject.SetActive(false);
            SetButton(throwButton, "닫기", ThrowItem);
        }

        private void SetButton(Button button, string text, UnityEngine.Events.UnityAction action)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
            TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();
            if (buttonText != null)
            {
                buttonText.text = text;
            }
        }

        // 퀘스트 진행도 업데이트
        private void UpdateQuestProgressForItem(ItemData item)
        {
            QuestManager questManager = QuestManager.Instance;

            foreach (QuestData quest in Resources.FindObjectsOfTypeAll<QuestData>())
            {
                if (quest == null) continue;

                if (questManager.IsQuestInProgress(quest.questID) && quest.targetID == item.itemName)
                {
                    questManager.UpdateQuestProgress(quest.questID, -1); // 버리면 퀘스트 진행도 감소
                    Debug.Log($"아이템 '{item.itemName}'를 버려서 퀘스트 '{quest.questName}'의 진행도가 감소했습니다.");
                }
            }
        }
        
    }
}