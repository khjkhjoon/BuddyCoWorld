using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Buddyco
{
    public class ActiveItem : MonoBehaviour
    {
        public enum ActiveItemType { EmptyHand, HandWarmer, IcePack }

        public ActiveItemType currentItem = ActiveItemType.EmptyHand;  // 현재 선택된 아이템
        
        private float temperature = 50f;
        private float temperatureChangeRate = 1f;  // 온도 변화 속도
        public bool isHandWarmerActive = false;  // 손난로 활성화 여부
        public bool isIcePackActive = false;  // 얼음팩 활성화 여부

        // UI 요소
        public Image activeItemImage;
        private Slider temperatureSlider;
        private Slider systemTemperatureSlider;
        private TMP_Text systemTemperatureText;

        // 아이템별 이미지 설정
        public Image emptyHandImage;  // 빈손 아이템 이미지
        public Image handWarmerImage;  // 손난로 아이템 이미지
        public Image icePackImage;    // 얼음팩 아이템 이미지

        private InventoryManager inventoryManager;

        void Start()
        {
            temperature = PlayerController.instance.temperature;
            temperatureSlider = UIManager.instance.temperatureSlider;
            systemTemperatureSlider = UIManager.instance.systemTemperatureSlider;
            systemTemperatureText = UIManager.instance.systemTemperatureText;
            systemTemperatureText.text = $"체온 : {(int)temperature}";
            temperature = 50f;

            inventoryManager = FindFirstObjectByType<InventoryManager>();
        }

        void Update()
        {
            HandleItemSwap();
            UpdateTemperature();
            UpdateUI();
        }

        private void HandleItemSwap()
        {
            if (Input.GetKeyDown(KeyCode.X))
            {
                // 다음 아이템 타입 계산
                ActiveItemType nextItem = GetNextAvailableItem();

                // 변경 가능한 아이템이 있는 경우에만 변경
                if (nextItem != currentItem)
                {
                    currentItem = nextItem;
                    ResetItemActivation();
                    ChangeItemPlayAudio(); // 아이템 변경 사운드

                    // 새 아이템 활성화
                    if (currentItem == ActiveItemType.HandWarmer)
                    {
                        isHandWarmerActive = true;
                    }
                    else if (currentItem == ActiveItemType.IcePack)
                    {
                        isIcePackActive = true;
                    }
                }
            }
        }

        private ActiveItemType GetNextAvailableItem()
        {
            // 현재 아이템 순서대로 다음 사용 가능한 아이템 찾기
            int currentIndex = (int)currentItem;
            int nextIndex = (currentIndex + 1) % System.Enum.GetValues(typeof(ActiveItemType)).Length;
            
            // 모든 아이템 타입을 순회하면서 사용 가능한 아이템 찾기
            for (int i = 0; i < System.Enum.GetValues(typeof(ActiveItemType)).Length; i++)
            {
                ActiveItemType checkingItem = (ActiveItemType)nextIndex;
                
                // 빈 손은 항상 사용 가능
                if (checkingItem == ActiveItemType.EmptyHand)
                {
                    return checkingItem;
                }
                
                // 손난로/얼음팩은 인벤토리에 있어야 사용 가능
                if (checkingItem == ActiveItemType.HandWarmer && 
                    inventoryManager.HasItem("손난로", 1))
                {
                    return checkingItem;
                }
                
                if (checkingItem == ActiveItemType.IcePack && 
                    inventoryManager.HasItem("얼음팩", 1))
                {
                    return checkingItem;
                }
                
                // 다음 아이템 확인
                nextIndex = (nextIndex + 1) % System.Enum.GetValues(typeof(ActiveItemType)).Length;
            }
            
            return currentItem; // 변경 가능한 아이템이 없으면 현재 아이템 유지
        }

        private void ResetItemActivation()
        {
            isHandWarmerActive = false;
            isIcePackActive = false;
        }

        // 온도를 시간에 따라 업데이트
        private void UpdateTemperature()
        {
            // 손난로가 활성화되었을 때 온도를 증가시킴
            if (currentItem == ActiveItemType.HandWarmer && isHandWarmerActive)
            {
                temperature += temperatureChangeRate * Time.deltaTime;  // 손난로는 온도를 올림
            }
            // 얼음팩이 활성화되었을 때 온도를 감소시킴
            else if (currentItem == ActiveItemType.IcePack && isIcePackActive)
            {
                temperature -= temperatureChangeRate * Time.deltaTime;  // 얼음팩은 온도를 내림
            }

            // 온도가 0도 이상 100도 이하로 유지되도록 제한
            temperature = Mathf.Clamp(temperature, 0f, 100f);
        }

        // UI 업데이트: 아이템 이미지 및 온도 슬라이더 업데이트
        private void UpdateUI()
        {
            switch (currentItem)
            {
                case ActiveItemType.EmptyHand:
                    activeItemImage.sprite = emptyHandImage.sprite;
                    break;
                case ActiveItemType.HandWarmer:
                    activeItemImage.sprite = handWarmerImage.sprite;
                    break;
                case ActiveItemType.IcePack:
                    activeItemImage.sprite = icePackImage.sprite;
                    break;
            }

            temperatureSlider.maxValue = 100f;
            temperatureSlider.minValue = 0f;
            temperatureSlider.value = PlayerController.instance.temperature;

            systemTemperatureSlider.maxValue = 100f;
            systemTemperatureSlider.minValue = 0f;
            systemTemperatureSlider.value = PlayerController.instance.temperature;

            systemTemperatureText.text = $"체온 : {(int)PlayerController.instance.temperature}";
        }

        public void ChangeItemPlayAudio()
        {
            this.GetComponent<RandomAudioPlayer>().PlayRandomClip();            
        }
    }
}