using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Buddyco
{
    [System.Serializable]
    public class SaveData
    {
        // 플레이어 데이터
        public float playerHealth;
        public float playerTemperature;
        public int playerCoin;
        public Vector3 playerPosition;
        public Quaternion playerRotation;
        public int playerDamage;
        public float playerMoveSpeed;
        public bool playerIsGood;

        public string currentSceneName;
        public float playerPosX;
        public float playerPosY;
        public float playerPosZ;
        public float playerRotX;
        public float playerRotY;
        public float playerRotZ;
        public float playerRotW;
        

        // 인벤토리 데이터
        public List<InventoryItemData> inventoryItems = new List<InventoryItemData>();

        // 농장 데이터
        public List<string> farmFriends = new List<string>();
        public string currentActiveFriend;

        // 퀘스트 데이터
        public List<QuestStatusData> questStatuses = new List<QuestStatusData>();

        // 상점 데이터
        public List<string> purchasedUniqueItems = new List<string>();

        // 게임 진행 상태
        public GameManager.State gameState;
        public bool hasPlayedOpening;
        public bool hasPlayedMainQuest;
        public bool hasPlayedEnding;
        public bool hasPlayedBossKill;
        public bool hasPlayedLoadHome;
    }

    [System.Serializable]
    public class InventoryItemData
    {
        public string itemName;
        public int amount;
    }

    [System.Serializable]
    public class QuestStatusData
    {
        public string questID;
        public int state; // QuestStatus.QuestState를 int로 저장
        public int currentAmount;
    }

    public class SaveLoadManager : MonoBehaviour
    {
        public static SaveLoadManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public static bool SaveFileExists(string saveFileName = "save")
        {
            string savePath = Path.Combine(Application.persistentDataPath, $"{saveFileName}.json");
            return File.Exists(savePath);
        }

        public void SaveGame(string saveFileName = "save")
        {
            SaveData saveData = new SaveData();

            // 플레이어 데이터 저장
            PlayerController player = PlayerController.instance;
            saveData.playerHealth = player.health;
            saveData.playerTemperature = player.temperature;
            saveData.playerCoin = player.coin;
            saveData.playerPosition = player.transform.position;
            saveData.playerRotation = player.transform.rotation;
            saveData.playerDamage = player.baseDamage + player.addDamage;
            saveData.playerMoveSpeed = player.baseMoveSpeed + player.addMoveSpeed;
            saveData.playerIsGood = player.isGood;

            // 플레이어 씬 정보 저장
            saveData.currentSceneName = SceneManager.GetActiveScene().name;
            
            // 플레이어 위치와 회전 저장
            saveData.playerPosX = player.transform.position.x;
            saveData.playerPosY = player.transform.position.y;
            saveData.playerPosZ = player.transform.position.z;
            
            saveData.playerRotX = player.transform.rotation.x;
            saveData.playerRotY = player.transform.rotation.y;
            saveData.playerRotZ = player.transform.rotation.z;
            saveData.playerRotW = player.transform.rotation.w;

            // 인벤토리 데이터 저장
            InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
            saveData.inventoryItems.Clear(); // 초기화

            foreach (var item in inventory.GetAllItems())
            {
                saveData.inventoryItems.Add(new InventoryItemData
                {
                    itemName = item.itemName,
                    amount = inventory.GetItemCount(item.itemName)
                });
            }

            // 농장 데이터 저장
            FarmManager farm = FindFirstObjectByType<FarmManager>();
            foreach (var friend in farm.GetAllFarmFriends())
            {
                saveData.farmFriends.Add(friend.friendName);
            }
            if (farm.CurrentlyActiveFriend != null)
            {
                saveData.currentActiveFriend = farm.CurrentlyActiveFriend.friendName;
            }

            // 퀘스트 데이터 저장
            foreach (var quest in QuestManager.Instance.questStatuses)
            {
                saveData.questStatuses.Add(new QuestStatusData
                {
                    questID = quest.questID,
                    state = (int)quest.state,
                    currentAmount = quest.currentAmount
                });
            }

            // 상점 데이터 저장
            saveData.purchasedUniqueItems.AddRange(ShopManager.instance.purchasedUniqueItems);

            // 게임 상태 저장
            saveData.gameState = GameManager.instance.state;
            saveData.hasPlayedOpening = GameManager.instance.hasPlayedOpening;
            saveData.hasPlayedMainQuest = GameManager.instance.hasPlayedMainQuest;
            saveData.hasPlayedEnding = GameManager.instance.hasPlayedEnding;
            saveData.hasPlayedBossKill = GameManager.instance.hasPlayedBossKill;
            saveData.hasPlayedLoadHome = GameManager.instance.hasPlayedLoadHome;

            // JSON으로 변환 후 파일 저장
            string jsonData = JsonUtility.ToJson(saveData, true);
            string savePath = Path.Combine(Application.persistentDataPath, $"{saveFileName}.json");
            
            File.WriteAllText(savePath, jsonData);
            Debug.Log($"게임 저장 완료: {savePath}");
        }

        public bool LoadGame(string saveFileName = "save")
        {
            string savePath = Path.Combine(Application.persistentDataPath, $"{saveFileName}.json");
            
            if (!File.Exists(savePath))
            {
                Debug.LogError("저장 파일이 없습니다.");
                return false;
            }

            string jsonData = File.ReadAllText(savePath);
            SaveData saveData = JsonUtility.FromJson<SaveData>(jsonData);

            // 플레이어 데이터 로드
            PlayerController player = PlayerController.instance;
            player.health = (int)saveData.playerHealth;
            player.temperature = saveData.playerTemperature;
            player.coin = saveData.playerCoin;
            player.transform.position = saveData.playerPosition;
            player.transform.rotation = saveData.playerRotation;
            player.baseDamage = 5; // 기본값
            player.addDamage = Mathf.Max(0, saveData.playerDamage - player.baseDamage);
            player.baseMoveSpeed = 3; // 기본값
            player.addMoveSpeed = Mathf.Max(0, (int)(saveData.playerMoveSpeed - player.baseMoveSpeed));
            player.isGood = saveData.playerIsGood;

            // 씬 로드
            if (!string.IsNullOrEmpty(saveData.currentSceneName))
            {
                if (SceneManager.GetActiveScene().name != saveData.currentSceneName)
                {
                    SceneManager.LoadScene(saveData.currentSceneName);
                    // 씬 로드 완료 후 위치 적용을 위해 코루틴 사용
                    StartCoroutine(LoadPlayerPositionAfterSceneLoad(saveData));
                    return true;
                }
                else
                {
                    // 같은 씬인 경우 바로 위치 적용
                    ApplyPlayerPosition(saveData);
                }
            }

            // 인벤토리 데이터 로드
            InventoryManager inventory = FindFirstObjectByType<InventoryManager>();
            inventory.ClearInventory(); // 기존 아이템 모두 제거
            
            foreach (var itemData in saveData.inventoryItems)
            {
                ItemData item = inventory.itemCollection.GetItem(itemData.itemName);
                if (item != null)
                {
                    inventory.AddItem(item, itemData.amount);
                }
            }

            // 농장 데이터 로드
            FarmManager farm = FindFirstObjectByType<FarmManager>();
            if (farm != null)
            {
                farm.ClearAllFriends(); // 기존 친구들 모두 제거

                // 저장된 친구들 로드
                foreach (var friendName in saveData.farmFriends)
                {
                    FarmData friend = farm.farmCollection.GetFriend(friendName);
                    if (friend != null)
                    {
                        farm.AddFriend(friend);
                    }
                    else
                    {
                        Debug.LogWarning($"친구 데이터를 찾을 수 없음: {friendName}");
                    }
                }

                // 현재 활성화된 친구 설정
                if (!string.IsNullOrEmpty(saveData.currentActiveFriend))
                {
                    FarmData activeFriend = farm.farmCollection.GetFriend(saveData.currentActiveFriend);
                    if (activeFriend != null)
                    {
                        farm.CurrentlyActiveFriend = activeFriend;
                        farm.UpdateActiveModel();
                    }
                }
            }

            // 퀘스트 데이터 로드
            QuestManager.Instance.questStatuses.Clear();
            foreach (var questData in saveData.questStatuses)
            {
                QuestStatus status = new QuestStatus(questData.questID)
                {
                    state = (QuestStatus.QuestState)questData.state,
                    currentAmount = questData.currentAmount
                };
                QuestManager.Instance.questStatuses.Add(status);
            }

            // 상점 데이터 로드
            ShopManager.instance.purchasedUniqueItems.Clear();
            ShopManager.instance.purchasedUniqueItems.UnionWith(saveData.purchasedUniqueItems);
            foreach (var itemName in saveData.purchasedUniqueItems)
            {
                ShopManager.instance.shopUIManager.UpdateUniqueItemButton(itemName, false);
            }

            // 게임 상태 로드
            GameManager.instance.state = saveData.gameState;
            GameManager.instance.hasPlayedOpening = saveData.hasPlayedOpening;
            GameManager.instance.hasPlayedMainQuest = saveData.hasPlayedMainQuest;
            GameManager.instance.hasPlayedEnding = saveData.hasPlayedEnding;
            GameManager.instance.hasPlayedBossKill = saveData.hasPlayedBossKill;
            GameManager.instance.hasPlayedLoadHome = saveData.hasPlayedLoadHome;

            Debug.Log("게임 불러오기 완료");
            return true;
        }

        private IEnumerator LoadPlayerPositionAfterSceneLoad(SaveData saveData)
        {
            // 씬 로딩이 완료될 때까지 대기
            while (SceneManager.GetActiveScene().name != saveData.currentSceneName)
            {
                yield return null;
            }
            
            // 위치 적용
            ApplyPlayerPosition(saveData);
        }

        private void ApplyPlayerPosition(SaveData saveData)
        {
            PlayerController player = PlayerController.instance;
            
            // 위치 설정
            Vector3 loadedPosition = new Vector3(
                saveData.playerPosX,
                saveData.playerPosY,
                saveData.playerPosZ);
            
            // 회전 설정
            Quaternion loadedRotation = new Quaternion(
                saveData.playerRotX,
                saveData.playerRotY,
                saveData.playerRotZ,
                saveData.playerRotW);
            
            player.transform.position = loadedPosition;
            player.transform.rotation = loadedRotation;
            
            // CharacterController가 있을 경우 추가 처리
            CharacterController charController = player.GetComponent<CharacterController>();
            if (charController != null)
            {
                charController.enabled = false;
                player.transform.position = loadedPosition;
                charController.enabled = true;
            }
        }
    }
}