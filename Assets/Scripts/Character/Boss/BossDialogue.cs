using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace Buddyco
{
    public class BossDialogue : MonoBehaviour, IInteractable
    {
        private Boss boss;
        private BossPatternController bossController;
        public string bossName;

        private GameObject player;
        private PlayerController playerController;
        private Transform playerTransform;
        private ThirdPersonCam cameraController;

        private Button questButton;
        private Button combatButton;
        private Button aiButton;

        public RandomAudioPlayer talkSourcePlayer;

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
            boss = GetComponent<Boss>();
            bossName = boss.enemyUnitData.unitName;
            bossController = boss.GetComponent<BossPatternController>();

            player = GameObject.FindWithTag("Player");

            questButton = UIManager.instance.dialogueQuestButton;
            combatButton = UIManager.instance.dialogueCombatButton;
            aiButton = UIManager.instance.dialogueAIButton;
        }

        public void Interact()
        {
            InitPlayer(player);

            if (playerController == null)
            {
                Debug.LogError("PlayerController가 아직 초기화되지 않았습니다!");
                return;
            }

            // 전투 리스너 추가
            UIManager.instance.dialogueCombatButton.onClick.RemoveAllListeners();  // 기존 리스너 제거
            UIManager.instance.dialogueCombatButton.onClick.AddListener(() =>
            {
                if (boss != null)
                {
                    bossController.StartCombat();  // 전투 시작

                    // HealthUI 활성화
                    var healthUI = UIManager.instance.interactableHealthSlider.GetComponent<HealthUI>();
                    if (healthUI != null)
                    {
                        healthUI.gameObject.SetActive(true);  // HealthUI 활성화
                        healthUI.BindTo(boss.GetComponent<Damageable>()); // Damageable과 바인딩
                        talkSourcePlayer?.AudioStop();
                    }
                }
            });

            UIManager.instance.DialogueActivate();
            UIManager.instance.dialogueNameText.text = bossName;
            UIManager.instance.ChoiceActivate(); // 초이스 박스 활성화

            TalkPlayAudio();
            StartText(boss.enemyUnitData);
            SetupButtons();

            playerTransform = player.transform;
            if (playerTransform != null) // 플레이어 위치 조정
            {
                Vector3 direction = playerTransform.position - transform.position;
                direction.y = 0;
                transform.rotation = Quaternion.LookRotation(direction);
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

        private void StartText(UnitData boss)
        {
            string pattern = @"@(.*?)@"; // @로 감싸진 부분을 추출하는 정규식
            Match match = Regex.Match(boss.unitPersona, pattern);
            if (match.Success)
            {
                string extractedText = match.Groups[1].Value;

                UIManager.instance.dialogueText.text = extractedText;  // 대사 출력
            }
        }

        private void SetupButtons()
        {
            // 비활성화
            questButton.gameObject.SetActive(false);
            aiButton.gameObject.SetActive(false);
            // 활성화
            combatButton.gameObject.SetActive(true);           
        }

        // 사운드
        public void TalkPlayAudio()
        {
            talkSourcePlayer?.PlayRandomClip();
        }
    }
}