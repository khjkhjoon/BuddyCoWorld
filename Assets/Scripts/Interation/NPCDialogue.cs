using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace Buddyco
{
    public class NPCDialogue : MonoBehaviour, IInteractable
    {
        private NPCController npcController;
        private GameObject player;

        public UnitData npc;
        private PlayerController playerController;
        private Transform playerTransform;
        private ThirdPersonCam cameraController;
        private QuestNPC questNPC;

        public RandomAudioPlayer talkPlayer;

        private Button questButton;
        private Button combatButton;
        private Button aiButton;

        private void OnEnable()
        {
            // 플레이어 생성 이벤트 구독
            GameManager.OnPlayerCreated += InitPlayer;
        }

        private void OnDisable()
        {
            // 이벤트 구독 해제 (메모리 누수 방지)
            GameManager.OnPlayerCreated -= InitPlayer;
        }

        private void Start()
        {
            questNPC = this.GetComponent<QuestNPC>();
            npcController = this.GetComponent<NPCController>();
            npc = npcController.npcUnitData;
            player = GameObject.FindWithTag("Player");

            questButton = UIManager.instance.dialogueQuestButton;
            combatButton = UIManager.instance.dialogueCombatButton;
            aiButton = UIManager.instance.dialogueAIButton;
        }

        public void Interact() // 대화 상호작용
        {
            InitPlayer(player);

            if (playerController == null)
            {
                Debug.LogError("PlayerController가 아직 초기화되지 않았습니다!");
                return;
            }

            // 퀘스트 버튼 리스너 설정
            questButton.onClick.RemoveAllListeners(); // 기존 리스너 제거
            questButton.onClick.AddListener(() =>
            {
                if (questNPC != null)
                    questNPC.ShowDialogue(); // 현재 NPC의 퀘스트 대화
            });

            // 전투 리스너 추가
            UIManager.instance.dialogueCombatButton.onClick.RemoveAllListeners();  // 기존 리스너 제거
            UIManager.instance.dialogueCombatButton.onClick.AddListener(() =>
            {
                if (npcController != null)
                {
                    npcController.StartCombat();  // NPC에 맞는 전투 시작
                    
                    // HealthUI 활성화
                    var healthUI = UIManager.instance.interactableHealthSlider.GetComponent<HealthUI>();
                    if (healthUI != null)
                    {
                        healthUI.gameObject.SetActive(true);  // HealthUI 활성화
                        healthUI.BindTo(npcController.GetComponent<Damageable>()); // Damageable과 바인딩
                        talkPlayer?.AudioStop();
                    }
                }
            });

            UIManager.instance.DialogueActivate();
            UIManager.instance.dialogueNameText.text = npc.unitName;
            UIManager.instance.ChoiceActivate(); // 초이스 박스 활성화

            TalkPlayAudio();
            StartText(npc);
            SetupButtons();

            playerTransform = player.transform;
            if (playerTransform != null) // 플레이어 위치 조정
            {
                Vector3 direction = playerTransform.position - transform.position;
                direction.y = 0;
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }

        private void SetupButtons()
        {
            // 초기화
            questButton.gameObject.SetActive(false);
            aiButton.gameObject.SetActive(false);
            combatButton.gameObject.SetActive(false);

            // 성향에 따른 버튼 활성화
            if (npc.unitPropensity > 0)
            {
                UIManager.instance.dialoguePropensity.sprite = UIManager.instance.goodPropensity;

                if (playerController.isGood)
                {
                    questButton.gameObject.SetActive(true);
                    aiButton.gameObject.SetActive(true);
                }
                else
                {
                    combatButton.gameObject.SetActive(true);
                }
            }
            else if (npc.unitPropensity < 0)
            {
                UIManager.instance.dialoguePropensity.sprite = UIManager.instance.evilPropensity;

                if (!playerController.isGood)
                {
                    questButton.gameObject.SetActive(true);
                    aiButton.gameObject.SetActive(true);
                }
                else
                {
                    combatButton.gameObject.SetActive(true);
                }
            }
        }

        private void StartText(UnitData npc)
        {
            string pattern = @"@(.*?)@"; // @로 감싸진 부분을 추출하는 정규식
            Match match = Regex.Match(npc.unitPersona, pattern);
            if (match.Success)
            {
                string extractedText = match.Groups[1].Value;

                UIManager.instance.dialogueText.text = extractedText;  // 대사 출력
            }
        }

        private void InitPlayer(GameObject playerObj)
        {
            player = playerObj;
            
            // 1. PlayerController 초기화
            playerController = player.GetComponent<PlayerController>();
            if (playerController == null) Debug.LogError("PlayerController 없음!");

            // 2. 태그로 Main Camera 찾기
            GameObject mainCamera = GameObject.FindWithTag("MainCamera");
            if (mainCamera != null)
            {
                cameraController = mainCamera.GetComponent<ThirdPersonCam>();
                if (cameraController == null) Debug.LogError("MainCamera에 ThirdPersonCam 없음!");
            }
            else
            {
                Debug.LogError("MainCamera 태그를 가진 객체 없음!");
            }
        }

        private void TalkPlayAudio()
        {
            talkPlayer?.PlayRandomClip();
        }
    }
}