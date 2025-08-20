using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Buddyco
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager instance;
        private NPCPrompt currentPromptNPC;
        public QuestNPC currentQuestNPC;
        public NPCController currentCombatNPC;

        public GameObject mainMenuPanel;
        public Button gameLoadButton;
        public Button systemGameLoadButton;
        public GameObject mainQuestMessage;

        public GameObject mapTitlePanel;
        public CanvasGroup mapTitleCanvasGroup;
        public TMP_Text mapTitleText;

        public TMP_Text interactionHintText; // 상호작용 텍스트
        public TMP_Text interactableNameText; // 상단 NPC 텍스트
        public Slider interactableHealthSlider; // 상단 적대NPC, 보스 체력바

        public Slider gatheringSlider;
        public TMP_Text gatheringText;

        public GameObject diePanel;

        public GameObject dialogueCanvas;
        public GameObject dialoguePanel;
        public GameObject dialogueChoice;
        public Button dialogueQuestButton;
        public Button dialogueCombatButton;
        public Button dialogueAIButton;

        public Sprite goodPropensity;
        public Sprite evilPropensity;
        public Image dialoguePropensity; // 하단 다이얼로그 NPC 성향
        public TMP_Text dialogueNameText; // 하단 다이얼로그 NPC 이름
        public TMP_Text dialogueText; // 하단 다이얼로그 NPC 대화
        
        public GameObject dialogueQuestChoice;
        public Button dialogueQuestCompleteButton;
        public Button dialogueQuestAcceptButton;
        public Button dialogueQuestRefuseButton;
        public TMP_Text questText;

        public GameObject dialogueQuit;

        public GameObject dialogueInput;
        public TMP_Text inputText;
        public Button inputButton;
        public TMP_Text answerText;

        public GameObject mapChoicePanel; // 맵 선택지
        public Button prevMapButton;
        public Button nextMapButton;

        public GameObject farmChoicePanel; // 농장 슬롯 선택지
        public Button farmActivateButton; // 활성화
        public Button farmReleaseButton; // 풀어주기
        public TMP_Text farmChoiceText;

        public GameObject inventoryChoicePanel; // 인벤토리 슬롯 선택지
        public Button inventoryConsumeButton; // 먹기
        public Button inventoryThrowButton; // 버리기
        public TMP_Text inventoryChoiceText;

        /* ㅡㅡㅡㅡㅡ UI 화면 시작 ㅡㅡㅡㅡㅡ */
        [Header("UI 화면")]
        #region UI 화면

        [SerializeField] private GameObject crossHair;
        [SerializeField] private GameObject statePanel;
        [SerializeField] private GameObject questPanel;
        [SerializeField] private GameObject miniMapPanel;
        [SerializeField] private GameObject activePanel;
        [SerializeField] private GameObject keyGuidePanel;

        #endregion
        /* ㅡㅡㅡㅡㅡ 인벤토리 ~ 시스템 끝 ㅡㅡㅡㅡㅡ */

        /* ㅡㅡㅡㅡㅡ 인벤토리 ~ 시스템 시작 ㅡㅡㅡㅡㅡ */
        [Header("인벤토리 ~ 시스템")]
        #region 인벤토리 ~ 시스템

        public GameObject menuPanel;

        [SerializeField] private GameObject characterPanel;
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private GameObject farmPanel;
        [SerializeField] private GameObject statPanel;
        [SerializeField] private GameObject worldMapPanel;
        [SerializeField] private GameObject systemPanel;

        private GameObject lastOpenedPanel; // 마지막으로 열린 패널 저장

        [Space]

        [SerializeField] private Button inventoryBtn;
        [SerializeField] private Button farmBtn;
        [SerializeField] private Button statBtn;
        [SerializeField] private Button worldMapBtn;
        [SerializeField] private Button systemBtn;

        [Space]
        
        [SerializeField] private Image inventoryIcon;
        [SerializeField] private Image farmIcon;
        [SerializeField] private Image statIcon;
        [SerializeField] private Image worldMapIcon;
        [SerializeField] private Image systemIcon;

        [Space]
        
        [SerializeField] private TMP_Text inventoryBtnText;
        [SerializeField] private TMP_Text inventoryCoinText;
        [SerializeField] private TMP_Text farmBtnText;
        [SerializeField] private TMP_Text statBtnText;
        [SerializeField] private TMP_Text worldMapBtnText;
        [SerializeField] private TMP_Text systemBtnText;

        private Color activeColor = new Color(1f, 0.686f, 0.337f); // #FFAE55 (RGB: 255, 174, 85)
        private int activeFontSize = 40;

        private Color defaultColor = new Color(1f, 1f, 1f); // 기본 텍스트 색상: #FFFFFF (흰색)
        private int defaultFontSize = 30; // 기본 폰트 크기: 30

        #endregion
        /* ㅡㅡㅡㅡㅡ 인벤토리 ~ 시스템 끝 ㅡㅡㅡㅡㅡ */

        /* ㅡㅡㅡㅡㅡ 스탯 시스템 시작 ㅡㅡㅡㅡㅡ */
        [Header("스탯 시스템")]
        #region 스탯 시스템

        [SerializeField] private Slider healthSlider;
        [SerializeField] private TMP_Text healthText;

        [SerializeField] private Slider systemHealthSlider;
        [SerializeField] private Slider systemPowerSlider;
        [SerializeField] private Slider systemMoveSpeedSlider;

        [SerializeField] private TMP_Text systemHealthText;
        [SerializeField] private TMP_Text systemPowerText;
        [SerializeField] private TMP_Text systemMoveSpeedText;

        #endregion
        /* ㅡㅡㅡㅡㅡ 스탯 시스템 끝 ㅡㅡㅡㅡㅡ */

        /* ㅡㅡㅡㅡㅡ 체온 시스템 시작 ㅡㅡㅡㅡㅡ */
        [Header("체온 시스템")]
        #region 체온 시스템

        public Slider temperatureSlider;
        [SerializeField] private Image temperatureSliderFill;
        [SerializeField] private Image temperatureCircleFill;

        public Slider systemTemperatureSlider;
        [SerializeField] private Image systemTemperatureSliderFill;
        [SerializeField] private Image systemTemperatureCircleFill;
        public TMP_Text systemTemperatureText;

        // 색상 코드
        private Color coldColor = new Color();
        private Color mediumColor = new Color();
        private Color hotColor = new Color();

        #endregion
        /* ㅡㅡㅡㅡㅡ 체온 시스템 끝 ㅡㅡㅡㅡㅡ */

        /* ㅡㅡㅡㅡㅡ 명성 시스템 시작 ㅡㅡㅡㅡㅡ */
        [Header("명성 시스템")]
        #region 명성 시스템
        
        [SerializeField] private GameObject evilIcon;
        [SerializeField] private GameObject goodIcon;

        [SerializeField] private GameObject systemEvilIcon;
        [SerializeField] private GameObject systemGoodIcon;

        [SerializeField] private TMP_Text systemPropensity;

        #endregion
        /* ㅡㅡㅡㅡㅡ 명성 시스템 끝 ㅡㅡㅡㅡㅡ */

        /* ㅡㅡㅡㅡㅡ 버프 시스템 시작 ㅡㅡㅡㅡㅡ */
        [Header("버프 시스템")]
        #region 버프 시스템

        public SkillType skillType;
        [SerializeField] private Image skillImage;

        // 버프 아이콘들을 담을 배열
        [SerializeField] private Image[] buffIcons; // BuffPanel 하위에 위치한 Image들
        [SerializeField] private GameObject buffPanel; // BuffPanel

        public Sprite noneIcon;
        public Sprite powerBoostIcon;
        public Sprite healthBoostIcon;
        public Sprite speedBoostIcon;
        public Sprite coinIcon;
        public Sprite burnIcon;
        public Sprite freezeIcon;

        #endregion
        /* ㅡㅡㅡㅡㅡ 버프 시스템 끝 ㅡㅡㅡㅡㅡ */

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            GameManager.instance.ShowCursorFunction();

            /* ㅡㅡㅡㅡㅡ 스탯 시스템 시작 ㅡㅡㅡㅡㅡ */

            // 체력 슬라이더
            healthSlider.value = PlayerController.instance.health;
            healthSlider.maxValue = PlayerController.instance.GetUnitData().maxHealth;
            systemHealthSlider.value = healthSlider.value;
            systemHealthSlider.maxValue = healthSlider.maxValue;

            // 공격력 슬라이더
            systemPowerSlider.value = PlayerController.instance.GetUnitData().Damage;
            systemPowerSlider.maxValue = PlayerController.instance.maxDamage;

            // 이동속도 슬라이더
            systemMoveSpeedSlider.value = PlayerController.instance.GetUnitData().moveSpeed;
            systemMoveSpeedSlider.maxValue = PlayerController.instance.maxMoveSpeed;

            // 체온 시스템
            ColorUtility.TryParseHtmlString("#203fbc", out coldColor);
            ColorUtility.TryParseHtmlString("#7dce4e", out mediumColor);
            ColorUtility.TryParseHtmlString("#db2e2e", out hotColor);

            temperatureSlider.onValueChanged.AddListener(TemperatureColorUpdateUI);  // 슬라이더 값이 변경될 때마다 색상 업데이트
            TemperatureColorUpdateUI(temperatureSlider.value);  // 초기 색상 업데이트

            systemTemperatureSlider.onValueChanged.AddListener(TemperatureColorUpdateUI);  // 슬라이더 값이 변경될 때마다 색상 업데이트
            TemperatureColorUpdateUI(systemTemperatureSlider.value);  // 초기 색상 업데이트

            /* ㅡㅡㅡㅡㅡ 스탯 시스템 끝 ㅡㅡㅡㅡㅡ */



            /* ㅡㅡㅡㅡㅡ 버프 시스템 시작 ㅡㅡㅡㅡㅡ */

            ActiveSkill activeSkill = FindFirstObjectByType<ActiveSkill>();
            if(activeSkill != null)
            {
                SkillType skillType = activeSkill.skillType; // 컴포넌트의 enum 값 가져오기
            }
            
            foreach (var icon in buffIcons)
            {
                icon.gameObject.SetActive(false); // 버프 아이콘 전체 비활성화
            }

            /* ㅡㅡㅡㅡㅡ 버프 시스템 끝 ㅡㅡㅡㅡㅡ */
        }

        private void Update()
        {
            /* ㅡㅡㅡㅡㅡ 인벤토리 ~ 시스템 시작 ㅡㅡㅡㅡㅡ */

            // "I" 키 눌렀을 때 (인벤토리)
            if (Input.GetKeyDown(KeyCode.I))
            {
                HandlePanelToggle(inventoryPanel);
            }

            // "N" 키 눌렀을 때 (농장)
            if (Input.GetKeyDown(KeyCode.N))
            {
                HandlePanelToggle(farmPanel);
            }

            // "K" 키 눌렀을 때 (스탯)
            if (Input.GetKeyDown(KeyCode.K))
            {
                HandlePanelToggle(statPanel);
            }

            // "M" 키 눌렀을 때 (월드맵)
            if (Input.GetKeyDown(KeyCode.M))
            {
                HandlePanelToggle(worldMapPanel);
            }

            // "O" 키 눌렀을 때 (시스템)
            if (Input.GetKeyDown(KeyCode.O))
            {
                // 시스템 패널만 열고, characterPanel은 닫음
                HandlePanelToggle(systemPanel);
            }

            // "Esc" 키 눌렀을 때 (메뉴 패널 비활성화)
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseMenu();
                GameManager.instance.HideCursorFunction(); // 마우스 커서 비활성화
            }

            CoinTextUpdateUI(); // 코인 텍스트 UI 업데이트

            /* ㅡㅡㅡㅡㅡ 인벤토리 ~ 시스템 끝 ㅡㅡㅡㅡㅡ */


            
            /* ㅡㅡㅡㅡㅡ 스탯 시스템 시작 ㅡㅡㅡㅡㅡ */

            HealthUpdateUI(); // 체력 UI 업데이트
            PowerUpdateUI(); // 공격력 UI 업데이트
            MoveSpeedUpdateUI(); // 이동속도 UI 업데이트

            PropensityUpdateUI(); // 명성 UI 업데이트

            /* ㅡㅡㅡㅡㅡ 스탯 시스템 끝 ㅡㅡㅡㅡㅡ */



            /* ㅡㅡㅡㅡㅡ 버프 시스템 시작 ㅡㅡㅡㅡㅡ */

            ActiveSkillUpdateUI(); // 액티브 스킬 UI 업데이트

            if(PlayerController.instance.temperature <= 0)
            {
                // 빙결 디버프 아이콘 띄우기
                ShowBuffIcon(5, freezeIcon);
            }
            else
            {
                // 빙결 디버프 아이콘 숨기기
                HideBuffIcon(5);
            }

            if(PlayerController.instance.temperature >= 100)
            {
                // 화상 디버프 아이콘 띄우기
                ShowBuffIcon(4, burnIcon);
            }
            else
            {
                // 화상 디버프 아이콘 숨기기
                HideBuffIcon(4);
            }

            /* ㅡㅡㅡㅡㅡ 버프 시스템 끝 ㅡㅡㅡㅡㅡ */
        }

        /* ㅡㅡㅡㅡㅡ 인벤토리 ~ 시스템 시작 ㅡㅡㅡㅡㅡ */

        // 패널을 토글하는 메서드
        private void HandlePanelToggle(GameObject panel)
        {
            if (menuPanel.activeSelf)
            {
                // 메뉴가 열려있다면, 이미 열린 패널을 닫는다
                if (lastOpenedPanel == panel)
                {
                    CloseMenu();
                    return;
                }
            }
            else
            {
                // 메뉴가 꺼져있다면, 메뉴를 열고 해당 패널을 활성화
                menuPanel.SetActive(true);
                GameManager.instance.state = GameManager.State.PAUSE;
                GameManager.instance.ShowCursorFunction(); // 마우스 커서 활성화
            }

            // 모든 패널 비활성화
            characterPanel.SetActive(false);
            inventoryPanel.SetActive(false);
            farmPanel.SetActive(false);
            statPanel.SetActive(false);
            worldMapPanel.SetActive(false);
            systemPanel.SetActive(false);

            // 조건에 따라 characterPanel 또는 systemPanel을 활성화
            if (panel == inventoryPanel || panel == farmPanel || panel == statPanel || panel == worldMapPanel)
            {
                characterPanel.SetActive(true); // 'characterPanel'을 활성화
                panel.SetActive(true); // 해당 패널만 활성화
            }
            else if (panel == systemPanel)
            {
                systemPanel.SetActive(true); // 'systemPanel'을 활성화
                UpdateLoadButtonInteractivity(); // 불러오기 버튼 활성화/비활성화
            }

            // 마지막으로 열린 패널 업데이트
            lastOpenedPanel = panel;

            // 각 버튼의 아이콘을 꺼주기
            DeActivateAllIcons();

            // 선택된 버튼의 아이콘 활성화 및 텍스트 색상과 크기 변경
            if (panel == inventoryPanel)
            {
                inventoryIcon.enabled = false; // 활성화된 버튼의 아이콘 끄기
                SetActiveButton(inventoryBtnText);
            }
            else if (panel == farmPanel)
            {
                farmIcon.enabled = false; // 활성화된 버튼의 아이콘 끄기
                SetActiveButton(farmBtnText);
            }
            else if (panel == statPanel)
            {
                statIcon.enabled = false; // 활성화된 버튼의 아이콘 끄기
                SetActiveButton(statBtnText);
            }
            else if (panel == worldMapPanel)
            {
                worldMapIcon.enabled = false; // 활성화된 버튼의 아이콘 끄기
                SetActiveButton(worldMapBtnText);
            }
            else if (panel == systemPanel)
            {
                systemIcon.enabled = false; // 활성화된 버튼의 아이콘 끄기
                SetActiveButton(systemBtnText);
            }
        }

        // 모든 아이콘 비활성화하는 메서드
        private void DeActivateAllIcons()
        {
            inventoryIcon.enabled = true;
            farmIcon.enabled = true;
            statIcon.enabled = true;
            worldMapIcon.enabled = true;
            systemIcon.enabled = true;
        }

        // 활성화된 버튼의 텍스트 색상과 폰트 크기 변경
        private void SetActiveButton(TMP_Text buttonText)
        {
            // 다른 버튼들은 기본 상태로 되돌리기
            ResetButtonText(inventoryBtnText);
            ResetButtonText(farmBtnText);
            ResetButtonText(statBtnText);
            ResetButtonText(worldMapBtnText);
            ResetButtonText(systemBtnText);

            // 선택된 버튼 텍스트 색상 및 폰트 크기 변경
            buttonText.color = activeColor;
            buttonText.fontSize = activeFontSize;

            // 텍스트 위치를 0만큼 이동 (활성화된 텍스트에만 적용)
            RectTransform rectTransform = buttonText.GetComponent<RectTransform>();
            
            // 활성화된 텍스트는 X값을 0으로 설정
            rectTransform.anchoredPosition = new Vector2(0, rectTransform.anchoredPosition.y);
        }

        // 버튼 텍스트를 기본 상태로 되돌리는 메서드
        private void ResetButtonText(TMP_Text buttonText)
        {
            buttonText.color = defaultColor;
            buttonText.fontSize = defaultFontSize;

            // 비활성화된 텍스트의 위치는 50으로 고정
            RectTransform rectTransform = buttonText.GetComponent<RectTransform>();
            rectTransform.anchoredPosition = new Vector2(50, rectTransform.anchoredPosition.y);  // X값을 50으로 설정
        }

        // 메뉴 패널을 비활성화하는 메서드
        private void CloseMenu()
        {
            menuPanel.SetActive(false);

            // 메뉴 패널이 꺼질 때 모든 하위 패널도 비활성화
            characterPanel.SetActive(false);
            inventoryPanel.SetActive(false);
            farmPanel.SetActive(false);
            statPanel.SetActive(false);
            worldMapPanel.SetActive(false);
            systemPanel.SetActive(false);

            GameManager.instance.HideCursorFunction(); // 마우스 커서 비활성화
            GameManager.instance.state = GameManager.State.PLAYING;
        }

        // 코인 업데이트 메서드
        public void CoinTextUpdateUI()
        {
            inventoryCoinText.text = $"{PlayerController.instance.coin}";
        }
        
        /* ㅡㅡㅡㅡㅡ 인벤토리 ~ 시스템 끝 ㅡㅡㅡㅡㅡ */

        /* ㅡㅡㅡㅡㅡ 스탯 시스템 시작 ㅡㅡㅡㅡㅡ */

        // 체력 시스템
        public void HealthUpdateUI()
        {
            // 현재 체력 슬라이더 업데이트
            healthSlider.value = PlayerController.instance.health;
            systemHealthSlider.value = healthSlider.value;

            // // 최대 체력 슬라이더 업데이트
            healthSlider.maxValue = PlayerController.instance.GetUnitData().maxHealth;
            systemHealthSlider.maxValue = healthSlider.maxValue;

            // 체력 텍스트 업데이트
            healthText.text = PlayerController.instance.health + " / " + PlayerController.instance.GetUnitData().maxHealth;
            systemHealthText.text = "체력 : " + healthText.text;

            // 체력 변경 시 현재 체력 값이 최대 체력 값을 넘지 않도록 조정
            if (PlayerController.instance.health >= PlayerController.instance.GetUnitData().maxHealth)
            {
                PlayerController.instance.health = PlayerController.instance.GetUnitData().maxHealth;
                healthSlider.value = PlayerController.instance.health;

                systemHealthSlider.value = healthSlider.value;
            }
        }

        // 파워 시스템
        public void PowerUpdateUI()
        {
            // 현재 공격력 슬라이더 업데이트 (+ 추가 이동속도)
            systemPowerSlider.value = PlayerController.instance.GetUnitData().Damage;

            // 최대 공격력 슬라이더 업데이트
            systemPowerSlider.maxValue = PlayerController.instance.maxDamage;

            // 공격력 텍스트 업데이트
            systemPowerText.text = "공격력 : " + PlayerController.instance.GetUnitData().Damage + $"<color=#FFAE55> (+ {PlayerController.instance.addDamage})</color>";

            // 공격력 변경 시, 현재 공격력 값이 최대 공격력 값을 넘지 않도록 조정
            if (PlayerController.instance.GetUnitData().Damage >= PlayerController.instance.maxDamage)
            {
                PlayerController.instance.GetUnitData().Damage = PlayerController.instance.maxDamage;
                systemPowerSlider.value = PlayerController.instance.GetUnitData().Damage;
            }
        }

        // 스피드 시스템
        public void MoveSpeedUpdateUI()
        {
            // 현재 이동속도 슬라이더 업데이트 (+ 추가 이동속도)
            systemMoveSpeedSlider.value = PlayerController.instance.GetUnitData().moveSpeed;

            // 최대 이동속도 슬라이더 업데이트
            systemMoveSpeedSlider.maxValue = PlayerController.instance.maxMoveSpeed;

            // 이동속도 슬라이더 업데이트
            systemMoveSpeedText.text = "이동속도 : " + PlayerController.instance.GetUnitData().moveSpeed + $"<color=#FFAE55> (+ {PlayerController.instance.addMoveSpeed})</color>";

            // 이동속도 변경 시, 현재 이동속도 값이 최대 이동속도 값을 넘지 않도록 조정
            if (PlayerController.instance.GetUnitData().moveSpeed >= PlayerController.instance.maxMoveSpeed)
            {
                PlayerController.instance.GetUnitData().moveSpeed = PlayerController.instance.maxMoveSpeed;
                systemMoveSpeedSlider.value = PlayerController.instance.GetUnitData().moveSpeed;
            }
        }

        // 체온 시스템
        void TemperatureColorUpdateUI(float value)
        {
            Color fillColor;

            if (value >= 66.6f)
            {
                fillColor = hotColor;
            }
            else if (value >= 33.3f)
            {
                fillColor = mediumColor;
            }
            else
            {
                fillColor = coldColor;
            }

            temperatureSliderFill.color = fillColor;
            temperatureCircleFill.color = fillColor;
            systemTemperatureSliderFill.color = fillColor;
            systemTemperatureCircleFill.color = fillColor;
        }

        // 명성 시스템
        public void PropensityUpdateUI()
        {
            if (PlayerController.instance.isGood) // 명성 1 이상이면 선, 1 미만이면 악
            {
                goodIcon.SetActive(true);
                evilIcon.SetActive(false);
                systemGoodIcon.SetActive(true);
                systemEvilIcon.SetActive(false);
            }
            else
            {
                goodIcon.SetActive(false);
                evilIcon.SetActive(true);
                systemGoodIcon.SetActive(false);
                systemEvilIcon.SetActive(true);
            }

            systemPropensity.text = "명성 : " + PlayerController.instance.GetUnitData().unitPropensity;
        }

        /* ㅡㅡㅡㅡㅡ 스탯 시스템 끝 ㅡㅡㅡㅡㅡ */

        /* ㅡㅡㅡㅡㅡ 버프 시스템 시작 ㅡㅡㅡㅡㅡ */

        // 액티브 스킬 업데이트
        public void ActiveSkillUpdateUI()
        {
            if(skillType == SkillType.None)
            {
                skillImage.sprite = noneIcon;
            }
            else if(skillType == SkillType.DamageBoost)
            {
                skillImage.sprite = powerBoostIcon;
            }
            else if(skillType == SkillType.HealthRegen)
            {
                skillImage.sprite = healthBoostIcon;
            }
            else if(skillType == SkillType.SpeedBoost)
            {
                skillImage.sprite = speedBoostIcon;
            }
            else if(skillType == SkillType.EarnCoins)
            {
                skillImage.sprite = coinIcon;
            }
        }

        // 버프 아이콘을 표시하는 함수 (지속시간 포함)
        public void ShowBuffIcon(int index, Sprite iconSprite)
        {
            // 1번부터 6번까지의 키 입력에 따라 아이콘 표시
            if (index >= 0 && index < buffIcons.Length)
            {
                buffIcons[index].gameObject.SetActive(true);  // 아이콘을 보이게 함
                buffIcons[index].sprite = iconSprite;  // 아이콘 이미지 설정
            }
        }

        // 아이콘을 즉시 숨기는 함수
        public void HideBuffIcon(int index)
        {
            if (index >= 0 && index < buffIcons.Length)
            {
                buffIcons[index].gameObject.SetActive(false);  // 아이콘을 숨김
            }
        }

        // 아이콘 전체 숨기기
        public void HideAllBuffIcons()
        {
            for (int i = 0; i < buffIcons.Length; i++) {
                buffIcons[i].gameObject.SetActive(false);
            }
        }

        // 아이콘을 일정 시간 후에 숨기는 함수
        public IEnumerator HideBuffIconAfterDuration(int index, float duration)
        {
            yield return new WaitForSeconds(duration);  // 지정된 시간 동안 대기
            buffIcons[index].gameObject.SetActive(false);  // 시간이 지나면 아이콘 숨기기
        }

        /* ㅡㅡㅡㅡㅡ 버프 시스템 끝 ㅡㅡㅡㅡㅡ */
                        
        public void UIActivate() // UI 활성화
        {
            crossHair.SetActive(true);
            statePanel.SetActive(true);
            questPanel.SetActive(true);
            miniMapPanel.SetActive(true);
            activePanel.SetActive(true);
            keyGuidePanel.SetActive(true);
        }

        public void UIDeActivate() // UI 비활성화
        {
            crossHair.SetActive(false);
            statePanel.SetActive(false);
            questPanel.SetActive(false);
            miniMapPanel.SetActive(false);
            activePanel.SetActive(false);
            keyGuidePanel.SetActive(false);
        }

        public void DialogueActivate() // 다이얼로그 활성화
        {
            DialogueReset(); // 다이얼로그 리셋
            dialoguePanel.SetActive(true); // 다이얼로그 패널 활성화

            GameManager.instance.ShowCursorFunction(); // 마우스 커서 활성화
            UIDeActivate();

            // 플레이어 상태 설정
            PlayerController.instance.isTalk = true;
            PlayerController.instance.SetInputBlock(true);
            
            // 카메라 포커싱
            if (PlayerController.instance.cameraSettings != null)
            {
                PlayerController.instance.cameraSettings.FocusOnTarget(transform);
            }
        }

        public void DialogueDeActivate() // 다이얼로그 비활성화
        {
            DialogueReset(); // 다이얼로그 리셋
            dialoguePanel.SetActive(false); // 다이얼로그 패널 비활성화

            GameManager.instance.HideCursorFunction(); // 마우스 커서 활성화
            UIActivate();

            // 플레이어 상태 설정
            PlayerController.instance.isTalk = false;
            PlayerController.instance.SetInputBlock(false);
            
            // 카메라 포커싱
            if (PlayerController.instance.cameraSettings != null)
            {
                PlayerController.instance.cameraSettings.ResetCamera();
            }
        }

        public void ChoiceActivate() // 초이스 활성화
        {
            dialogueChoice.SetActive(true);
        }

        public void ChoiceDeActivate() // 초이스 비활성화
        {
            dialogueChoice.SetActive(false);
        }

        public void ActivateInput(NPCPrompt npcPrompt) // 인풋 리스너 연결
        {
            inputButton.onClick.RemoveAllListeners();   // 이전 리스너 제거
            currentPromptNPC = npcPrompt;               // 현재 NPC 저장
            npcPrompt.SetAnswerText(answerText);        // answerText 넘겨주기
            inputButton.onClick.AddListener(npcPrompt.AiRequest); // 새 리스너 등록
        }

        public void ClearInput() // 인풋 리스너 정리
        {
            inputButton.onClick.RemoveAllListeners();
            currentPromptNPC = null;
        }

        public void InputActivate() // 인풋 활성화
        {
            dialogueInput.SetActive(true);
        }

        public void InputDeActivate() // 인풋 비활성화
        {
            dialogueInput.SetActive(false);
        }

        public void QuitActivate() // 나가기 활성화
        {
            dialogueQuit.SetActive(true);
        }

        public void QuitDeActivate() // 나가기 비활성화
        {
            dialogueQuit.SetActive(false);
        }

        public void DialogueReset() // 다이얼로그 리셋
        {
            ChoiceDeActivate(); // 초이스 비활성화
            dialogueQuestChoice.SetActive(false); // 퀘스트 초이스 비활성화
            InputDeActivate(); // 인풋 비활성화
            QuitDeActivate(); // 나가기 비활성화
        }

        public void MapChoiceActivate() // 맵 선택 활성화
        {
            mapChoicePanel.SetActive(true);

            GameManager.instance.ShowCursorFunction(); // 마우스 커서 활성화
        }

        public void MapChoiceDeActivate() // 맵 선택 비활성화
        {
            mapChoicePanel.SetActive(false);
        }

        public void UpdateLoadButtonInteractivity()
        {
            if (gameLoadButton != null)
            {
                // 저장 파일이 있으면 버튼 활성화, 없으면 비활성화
                bool saveExists = SaveLoadManager.SaveFileExists();
                gameLoadButton.gameObject.SetActive(saveExists);
                systemGameLoadButton.gameObject.SetActive(saveExists);
            }
        } // 불러오기 설정
    }
}