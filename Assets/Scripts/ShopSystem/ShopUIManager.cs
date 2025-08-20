using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

namespace Buddyco
{
    public class ShopUIManager : MonoBehaviour
    {
        public static ShopUIManager instance;

        private ShopNPC shopNPC;

        // UI 참조 (계층 구조에 맞게 설정)
        [Header("Dialogue UI")]
        [SerializeField] private GameObject dialogueBackground;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text dialogueText;

        [Header("Choice UI")]
        [SerializeField] private GameObject shopChoiceBackground;
        [SerializeField] private Button buyButton;
        [SerializeField] private Button sellButton;
        [SerializeField] private Button closeButton;

        [Header("Buy UI")]
        [SerializeField] private GameObject shopBuyBackground;
        [SerializeField] private Button buyPotionButton;
        [SerializeField] private Button buyHandwarmerButton;
        [SerializeField] private Button buyIcePackButton;

        [Header("Sell UI")]
        [SerializeField] private GameObject shopSellBackground;
        [SerializeField] private List<GameObject> itemBGs = new List<GameObject>();

        [Header("Coin UI")]
        [SerializeField] private TMP_Text playerCoinText;

        [Header("Lock UI")]
        [SerializeField] private GameObject handwarmerLock;
        [SerializeField] private GameObject icePackLock;

        [Header("Confirm UI")]
        public GameObject shopConfirmPanel;
        public TMP_Text shopConfirmText;
        public Button shopYesButton;
        public Button shopNoButton;

        private ItemData currentConfirmItem;
        private bool isBuyMode;

        private Dictionary<string, (Button button, GameObject lockObj)> uniqueItemButtons;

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

            shopNPC = FindFirstObjectByType<ShopNPC>();

            // 버튼 이벤트 초기화
            buyButton.onClick.AddListener(OpenBuyUI);
            sellButton.onClick.AddListener(OpenSellUI);
            closeButton.onClick.AddListener(CloseAllUI);

            buyPotionButton.onClick.AddListener(() => BuyItem("포션"));
            buyHandwarmerButton.onClick.AddListener(() => BuyItem("손난로"));
            buyIcePackButton.onClick.AddListener(() => BuyItem("얼음팩"));

            // 고유 아이템 버튼 매핑
            uniqueItemButtons = new Dictionary<string, (Button, GameObject)>
            {
                { "손난로", (buyHandwarmerButton, handwarmerLock) },
                { "얼음팩", (buyIcePackButton, icePackLock) }
            };

            // 확인 패널 버튼 이벤트 추가
            shopYesButton.onClick.AddListener(OnConfirmYes);
            shopNoButton.onClick.AddListener(OnConfirmNo);
        }

        private void Update()
        {
            UpdateCoinUI();
        }

        public void OpenShop(string npcName, string greeting)
        {
            // 1. Dialogue Background 활성화
            dialogueBackground.SetActive(true);
            nameText.text = npcName;
            dialogueText.text = greeting;

            // 2. Choice UI 활성화
            shopChoiceBackground.SetActive(true);
            
            // 3. 다른 UI는 비활성화
            shopBuyBackground.SetActive(false);
            shopSellBackground.SetActive(false);

            UIManager.instance.dialogueChoice.SetActive(false);
            UIManager.instance.UIDeActivate();

            // 플레이어 상태 설정
            PlayerController.instance.isTalk = true;
            PlayerController.instance.SetInputBlock(true);
            
            // 카메라 포커싱
            if (PlayerController.instance.cameraSettings != null)
            {
                PlayerController.instance.cameraSettings.FocusOnTarget(transform);
            }
        }

        private void OpenBuyUI()
        {
            shopBuyBackground.SetActive(true);
            shopSellBackground.SetActive(false);

            shopNPC = FindFirstObjectByType<ShopNPC>();
            dialogueText.text = shopNPC.greetings[0];
        }

        private void OpenSellUI()
        {
            shopBuyBackground.SetActive(false);
            shopSellBackground.SetActive(true);

            shopNPC = FindFirstObjectByType<ShopNPC>();
            dialogueText.text = shopNPC.greetings[1];
            UpdateSellItems();
        }

        public void CloseAllUI()
        {
            dialogueBackground.SetActive(false);
            shopChoiceBackground.SetActive(false);
            shopBuyBackground.SetActive(false);
            shopSellBackground.SetActive(false);

            UIManager.instance.UIActivate();

            // 플레이어 상태 설정
            PlayerController.instance.isTalk = false;
            PlayerController.instance.SetInputBlock(false);
            
            // 카메라 포커싱
            if (PlayerController.instance.cameraSettings != null)
            {
                PlayerController.instance.cameraSettings.ResetCamera();
            }
        }

        public void UpdateCoinUI()
        {
            playerCoinText.text = $"{PlayerController.instance.coin}";
        }

        public void UpdateSellItems()
        {
            List<ItemData> sellableItems = ShopManager.instance.GetPlayerSellableItems();
            
            // 판매 가능한 아이템만 필터링
            var filteredItems = sellableItems.FindAll(item => 
                item.itemName == "고기" || 
                item.itemName == "생선" || 
                item.itemName == "사과" || 
                item.itemName == "토마토");

            for (int i = 0; i < itemBGs.Count; i++)
            {
                if (i < filteredItems.Count)
                {
                    itemBGs[i].SetActive(true);
                    ShopItemSlot slot = itemBGs[i].GetComponent<ShopItemSlot>();
                    if (slot != null)
                    {
                        slot.Setup(filteredItems[i], false); // false = 판매 모드
                    }
                }
                else
                {
                    itemBGs[i].SetActive(false);
                }
            }
        }

        public void BuyItem(string itemName)
        {
            ItemData item = ShopManager.instance.GetItemData(itemName);
            if (item != null)
            {
                ShowBuyConfirm(item);
            }
        }

        public void UpdateUniqueItemButton(string itemName, bool canBuy)
        {
            if (uniqueItemButtons.TryGetValue(itemName, out var buttonData))
            {
                buttonData.button.interactable = canBuy;
                buttonData.lockObj.SetActive(!canBuy);

                // 버튼 텍스트 업데이트 (옵션)
                TMP_Text buttonText = buttonData.button.GetComponentInChildren<TMP_Text>();
                if (buttonText != null)
                {
                    buttonText.text = canBuy ? "구매" : "구매 완료";
                    buttonText.color = canBuy ? Color.white : new Color(0.7f, 0.7f, 0.7f);
                }
            }
        }

        // 구매 확인창 표시
        public void ShowBuyConfirm(ItemData item)
        {
            currentConfirmItem = item;
            isBuyMode = true;
            
            shopConfirmText.text = $"{item.itemName} 1개를\n구매 하시겠습니까?";
            ResetConfirmButtons(); // 버튼 상태 초기화 추가
            shopConfirmPanel.SetActive(true);
        }

        // 판매 확인창 표시
        public void ShowSellConfirm(ItemData item)
        {
            currentConfirmItem = item;
            isBuyMode = false;
            
            shopConfirmText.text = $"{item.itemName} 1개를\n판매 하시겠습니까?";
            ResetConfirmButtons(); // 버튼 상태 초기화 추가
            shopConfirmPanel.SetActive(true);
        }

        // 확인 버튼 처리
        private void OnConfirmYes()
        {
            if (currentConfirmItem == null) return;
            
            // 닫기 버튼 상태 확인
            if (shopYesButton.GetComponentInChildren<TMP_Text>().text == "닫기")
            {
                shopConfirmPanel.SetActive(false);
                return;
            }
            
            if (isBuyMode)
            {
                bool success = ShopManager.instance.BuyItem(currentConfirmItem.itemName);
                if (success)
                {
                    shopConfirmText.text = $"금화 {currentConfirmItem.price}개를 지불하여\n{currentConfirmItem.itemName} 1개를 구매하였습니다.";
                    shopYesButton.GetComponentInChildren<TMP_Text>().text = "닫기";
                    shopNoButton.gameObject.SetActive(false);
                }
                else
                {
                    shopConfirmPanel.SetActive(false);
                }
            }
            else
            {
                ShopManager.instance.SellItem(currentConfirmItem);

                // 퀘스트 진행도 업데이트
                QuestManager.Instance?.UpdateQuestProgressForItemRemoval(currentConfirmItem.itemName, 1);
                
                shopConfirmText.text = $"{currentConfirmItem.itemName} 1개를 판매하여\n금화 {currentConfirmItem.price}개를 받으셨습니다.";
                shopYesButton.GetComponentInChildren<TMP_Text>().text = "닫기";
                shopNoButton.gameObject.SetActive(false);
                
                UpdateSellItems();
            }
        }

        // 취소 버튼 처리
        private void OnConfirmNo()
        {
            shopConfirmPanel.SetActive(false);
            ResetConfirmButtons(); // 버튼 상태 초기화
        }

        // 버튼 상태 초기화
        private void ResetConfirmButtons()
        {
            shopYesButton.GetComponentInChildren<TMP_Text>().text = "예";
            shopNoButton.GetComponentInChildren<TMP_Text>().text = "아니요";
            shopNoButton.gameObject.SetActive(true);
        }
    }
}