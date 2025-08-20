using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Buddyco
{
    public class MapManager : MonoBehaviour
    {
        public static MapManager instance;
        [SerializeField] private ActiveItem activeItem;

        public enum MapType
        {
            Paradise,
            Desert,
            Snow,
            Rock
        }

        public MapType currentIsland;
        private float temperature;
        private float temperatureTime;

        public TMP_Text mapTitleText;
        private TMP_Text temperatureText;

        float healthDecreaseTimer = 0f;

        private Button prevMapButton;
        private Button nextMapButton;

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

        void Start()
        {
            temperature = PlayerController.instance.temperature;
            mapTitleText = UIManager.instance.mapTitleText;
            temperatureText = UIManager.instance.systemTemperatureText;

            prevMapButton = UIManager.instance.prevMapButton;
            nextMapButton = UIManager.instance.nextMapButton;

            prevMapButton.onClick.RemoveAllListeners(); // 기존 리스너 제거
            nextMapButton.onClick.RemoveAllListeners();

            prevMapButton.onClick.AddListener(PrevMapMove);
            nextMapButton.onClick.AddListener(NextMapMove);

            nextMapButton.gameObject.SetActive(false);
        }

        void Update()
        {
            UpdateIslandInfo();
        }

        public void ChangeIsland(MapType newIsland)
        {
            currentIsland = newIsland;
            UpdateIslandInfo();
        }

        public void UpdateIslandInfo()
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

            // 현재 씬 인덱스에 맞게 enum을 설정
            switch (currentSceneIndex)
            {
                case 0: // 푸른낙원 섬
                    currentIsland = MapType.Paradise;
                    mapTitleText.text = "푸른낙원 섬";
                    if (!activeItem.isHandWarmerActive && !activeItem.isIcePackActive) // 맨손
                    {
                        temperatureTime = 0f;
                    }
                    else if (activeItem.isHandWarmerActive) // 손난로 활성화
                    {
                        DecreaseTemperature();
                        temperatureTime = -1f;
                    }
                    else if (activeItem.isIcePackActive) // 얼음팩 비활성화
                    {
                        DecreaseTemperature();
                        temperatureTime = 1f;
                    }
                    break;
                case 1: // 눈꽃 섬
                    currentIsland = MapType.Snow;
                    mapTitleText.text = "눈꽃 섬";
                    if (!activeItem.isHandWarmerActive && !activeItem.isIcePackActive) // 맨손
                    {
                        DecreaseTemperature();
                        temperatureTime = 1f;
                    }
                    else if (activeItem.isHandWarmerActive) // 손난로 활성화
                    {
                        DecreaseTemperature();
                        temperatureTime = -1f;
                    }
                    else if (activeItem.isIcePackActive) // 얼음팩 비활성화
                    {
                        DecreaseTemperature();
                        temperatureTime = 2f;
                    }
                    break;
                case 2: // 황금모래 섬
                    currentIsland = MapType.Desert;
                    mapTitleText.text = "황금모래 섬";
                    if (!activeItem.isIcePackActive && !activeItem.isHandWarmerActive) // 맨손
                    {
                        IncreaseTemperature();
                        temperatureTime = 1f;
                    }
                    else if (activeItem.isIcePackActive) // 얼음팩 활성화
                    {
                        IncreaseTemperature();
                        temperatureTime = -1f;
                    }
                    else if (activeItem.isHandWarmerActive) // 손난로 활성화
                    {
                        IncreaseTemperature();
                        temperatureTime = 2f;
                    }
                    break;
                case 3: // 붉은바위섬
                    currentIsland = MapType.Rock;
                    mapTitleText.text = "붉은바위 섬";
                    if (!activeItem.isHandWarmerActive && !activeItem.isIcePackActive) // 맨손
                    {
                        temperatureTime = 0f;
                    }
                    else if (activeItem.isHandWarmerActive) // 손난로 활성화
                    {
                        DecreaseTemperature();
                        temperatureTime = -1f;
                    }
                    else if (activeItem.isIcePackActive) // 얼음팩 비활성화
                    {
                        DecreaseTemperature();
                        temperatureTime = 1f;
                    }
                    break;
                default:
                    break;
            }
        }

        void DecreaseTemperature()
        {
            PlayerController.instance.temperature -= temperatureTime * Time.deltaTime;
            PlayerController.instance.temperature = Mathf.Clamp(PlayerController.instance.temperature, 0f, 100f);

            TemperatureBad();
        }

        void IncreaseTemperature()
        {
            PlayerController.instance.temperature += temperatureTime * Time.deltaTime;
            PlayerController.instance.temperature = Mathf.Clamp(PlayerController.instance.temperature, 0f, 100f);

            TemperatureBad();
        }

        void TemperatureBad()
        {
            // 체온이 0 이하이거나 100 이상일 때 체력 감소를 시작
            if (PlayerController.instance.temperature <= 0 || PlayerController.instance.temperature >= 100)
            {
                // 체력 감소 타이머 업데이트
                healthDecreaseTimer += Time.deltaTime;

                // 타이머가 3초마다 1씩 감소하도록 설정
                if (healthDecreaseTimer >= 3f)
                {
                    PlayerController.instance.health -= 1;
                    healthDecreaseTimer = 0f; // 타이머 초기화
                }
            }
        }

        private void PrevMapMove()
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

            // 현재 씬 인덱스에 맞게 enum을 설정
            switch (currentSceneIndex)
            {
                case 0: // 푸른낙원 섬
                prevMapButton.gameObject.SetActive(false);
                SetButton(nextMapButton, "눈꽃 섬", GoingSnow);
                nextMapButton.gameObject.SetActive(true);
                break;

                case 1: // 눈꽃 섬
                SetButton(prevMapButton, "푸른낙원 섬", GoingParadise);
                prevMapButton.gameObject.SetActive(true);
                SetButton(nextMapButton, "황금모래 섬", GoingDesert);
                nextMapButton.gameObject.SetActive(true);
                break;

                case 2: // 황금모래 섬
                SetButton(prevMapButton, "눈꽃 섬", GoingSnow);
                prevMapButton.gameObject.SetActive(true);
                SetButton(nextMapButton, "붉은바위 섬", GoingRock);
                nextMapButton.gameObject.SetActive(true);
                break;
                
                case 3: // 붉은바위 섬
                SetButton(prevMapButton, "황금모래 섬", GoingDesert);
                prevMapButton.gameObject.SetActive(true);
                SetButton(nextMapButton, "푸른낙원 섬", GoingParadise);
                nextMapButton.gameObject.SetActive(true);
                break;
            }
        }

        private void NextMapMove()
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

            // 현재 씬 인덱스에 맞게 enum을 설정
            switch (currentSceneIndex)
            {
                case 0: // 푸른낙원 섬
                SetButton(nextMapButton, "눈꽃 섬", GoingSnow);
                nextMapButton.gameObject.SetActive(true);
                break;

                case 1: // 눈꽃 섬
                SetButton(nextMapButton, "황금모래 섬", GoingDesert);
                nextMapButton.gameObject.SetActive(true);
                break;

                case 2: // 황금모래 섬
                SetButton(nextMapButton, "붉은바위 섬", GoingRock);
                nextMapButton.gameObject.SetActive(true);
                break;
                
                case 3: // 붉은바위 섬
                SetButton(nextMapButton, "푸른낙원 섬", GoingParadise);
                nextMapButton.gameObject.SetActive(true);
                break;
            }
        }

        public void UpdateMapButtons()
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

            switch (currentSceneIndex)
            {
                case 0:
                    prevMapButton.gameObject.SetActive(false);
                    SetButton(nextMapButton, "눈꽃 섬", GoingSnow);
                    break;

                case 1:
                    SetButton(prevMapButton, "푸른낙원 섬", GoingParadise);
                    SetButton(nextMapButton, "황금모래 섬", GoingDesert);
                    break;

                case 2:
                    SetButton(prevMapButton, "눈꽃 섬", GoingSnow);
                    SetButton(nextMapButton, "붉은바위 섬", GoingRock);
                    break;

                case 3:
                    SetButton(prevMapButton, "황금모래 섬", GoingDesert);
                    SetButton(nextMapButton, "푸른낙원 섬", GoingParadise);
                    break;
            }

            prevMapButton.gameObject.SetActive(currentSceneIndex != 0);
            nextMapButton.gameObject.SetActive(true); // 항상 하나는 있음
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

        public void GoingParadise()
        {
            SceneLoader.Instance.LoadScene("Paradise Scene", () =>
            {
                PlayerInstance.instance?.SetPlayerPosition(0);
                UpdateIslandInfo();
                UpdateMapButtons();
                UIManager.instance.MapChoiceDeActivate();
            });
        }

        public void GoingSnow()
        {
            SceneLoader.Instance.LoadScene("Snow Scene", () =>
            {
                PlayerInstance.instance?.SetPlayerPosition(1);
                UpdateIslandInfo();
                UpdateMapButtons();
                UIManager.instance.MapChoiceDeActivate();
            });
        }

        public void GoingDesert()
        {
            SceneLoader.Instance.LoadScene("Desert Scene", () =>
            {
                PlayerInstance.instance?.SetPlayerPosition(2);
                UpdateIslandInfo();
                UpdateMapButtons();
                UIManager.instance.MapChoiceDeActivate();
            });
        }

        public void GoingRock()
        {
            SceneLoader.Instance.LoadScene("Rock Scene", () =>
            {
                PlayerInstance.instance?.SetPlayerPosition(3);
                UpdateIslandInfo();
                UpdateMapButtons();
                UIManager.instance.MapChoiceDeActivate();
            });
        }

    }
}