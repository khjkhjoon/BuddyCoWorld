using Buddyco;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using System;
using System.Collections;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public static Action<GameObject> OnPlayerCreated; 

    private static GameObject playerInstance;
    public GameObject playerPrefab;

    private FarmManager farmManager;
    [SerializeField] private Transform farmUIParent;

    public enum State
    {
        MAINMENU,
        PLAYING,
        PAUSE,
        ENDING,
        DIE
    }

    public State state;
    public bool hasPlayedOpening;
    public bool hasPlayedMainQuest;
    public bool hasPlayedEnding;
    public bool hasPlayedBossKill;
    public bool hasPlayedLoadHome;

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

        // 플레이어가 이미 존재하는지 확인
        if (playerInstance == null)
        {
            playerInstance = Instantiate(playerPrefab);
            DontDestroyOnLoad(playerInstance);
        }

        farmManager = playerInstance.GetComponentInChildren<FarmManager>();

        // farmUIParent는 UI 쪽 슬롯 부모
        List<FarmSlot> farmSlots = farmUIParent.GetComponentsInChildren<FarmSlot>().ToList();
        farmManager.SetSlots(farmSlots);
        
        StartCoroutine(NotifyPlayerCreatedWhenReady());
    }

    private void Start()
    {
        state = State.MAINMENU;

        farmManager?.ClearAllSlots();
    }

    private IEnumerator NotifyPlayerCreatedWhenReady()
    {
        yield return new WaitUntil(() => playerInstance.GetComponent<PlayerController>() != null);
        yield return null; // 프레임 하나 더 기다려서 Awake/Start 다 끝내기

        OnPlayerCreated?.Invoke(playerInstance);
    }

    void Update()
    {
        switch (state)
        {
            case State.MAINMENU:
                Time.timeScale = 0;
                ShowCursorFunction();
                
                UIManager.instance.mainMenuPanel.SetActive(true);
                UIManager.instance.UpdateLoadButtonInteractivity();
                break;

            case State.PLAYING:
                Time.timeScale = 1;

                UIManager.instance.mainMenuPanel.SetActive(false);
                break;

            case State.PAUSE:
                Time.timeScale = 0;
                break;

            case State.ENDING:

                break;

            case State.DIE:
                Time.timeScale = 0.1f;
                ShowCursorFunction();

                UIManager.instance.UIDeActivate();
                UIManager.instance.diePanel.SetActive(true);

                break;
        }

        if (Input.GetKeyDown(KeyCode.E)) // 테스트
        {
            if (farmManager != null && farmManager.farmCollection != null && farmManager.farmCollection.friends.Count > 0)
            {
                // 랜덤 인덱스로 친구를 선택
                int randomIndex = UnityEngine.Random.Range(0, farmManager.farmCollection.friends.Count);
                FarmData randomFriend = farmManager.farmCollection.friends[randomIndex];

                Debug.Log($"불러온 친구: {randomFriend.friendName}");

                // **항상 하이라키 순서대로 비어 있는 첫 번째 슬롯을 찾기**
                foreach (var slot in FarmSlot.allSlots)
                {
                    if (slot.IsEmpty()) // 첫 번째 비어있는 슬롯을 찾으면 즉시 추가
                    {
                        slot.SetFriend(randomFriend);
                        slot.UpdateUI(); // UI 강제 갱신
                        Debug.Log($"친구 {randomFriend.friendName}이(가) {slot.gameObject.name} 슬롯에 추가됨");
                        return;
                    }
                }

                Debug.Log("슬롯이 가득 차서 친구를 추가할 수 없습니다.");
            }
            else
            {
                Debug.Log("불러올 친구가 없습니다.");
            }
        }
        
    }

    public void OnButtonStart() // 게임 시작
    {
        state = State.PLAYING;
        UIManager.instance.mainMenuPanel.SetActive(false);
        HideCursorFunction();

        GameReset();
    }

    public void OnButtonSave() // 게임 저장
    {
        SaveLoadManager.Instance.SaveGame();
    }

    public void OnButtonLoad() // 게임 불러오기
    {
        if (SaveLoadManager.Instance == null)
        {
            GameObject saveLoadObj = new GameObject("SaveLoadManager");
            saveLoadObj.AddComponent<SaveLoadManager>();
        }
        
        if (SaveLoadManager.Instance.LoadGame())
        {
            state = State.PLAYING;
            UIManager.instance.mainMenuPanel.SetActive(false);
            HideCursorFunction();
            
            // 플레이어 리스폰 대신 저장된 위치 사용
            PlayerController.instance.RespawnFinished();
        }
    }

    public void OnButtonQuit() // 게임 종료
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public void OnButtonTitle() // 타이틀로 가기
    {
        SceneManager.LoadScene(0);
        UIManager.instance.mainMenuPanel.SetActive(true);
        UIManager.instance.menuPanel.SetActive(false);
        state = State.MAINMENU;

        // 캐릭터 상태 초기화 하는 내용 필요
    }

    private void ConditionReset()
    {
        PlayerController.instance.RespawnFinished();
    }

    private void GameReset()
    {
        ConditionReset();

        hasPlayedOpening = false;
        hasPlayedMainQuest = false;
        hasPlayedEnding = false;
        hasPlayedBossKill = false;
        hasPlayedLoadHome = false;

        PlayerController.instance.coin = 0;
        PlayerController.instance.GetUnitData().unitPropensity = 1;

        InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
        inventory.ClearInventory(); // 기존 아이템 모두 제거

        farmManager?.ClearAllFriends(); // 기존 친구들 모두 제거

        QuestManager.Instance.questStatuses.Clear(); // 퀘스트 진행 모두 제거

        ShopManager.instance.purchasedUniqueItems.Clear(); // 상점 구매 내역 모두 제거
    }

    public void OnButtonRespawn()
    {
        HideCursorFunction();
        ConditionReset();

        state = State.PLAYING;
        
        MapManager.instance.GoingParadise();
        PlayerController.instance.RespawnFinished();

        UIManager.instance.diePanel.SetActive(false);
        UIManager.instance.UIActivate();
    }


    // 마우스를 숨기고 잠그는 함수
    public void HideCursorFunction()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // 마우스를 보이게 하고 잠금을 해제하는 함수
    public void ShowCursorFunction()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
