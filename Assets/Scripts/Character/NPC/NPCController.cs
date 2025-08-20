using System.Collections;
using System.Collections.Generic;
using Buddyco.Message;
using UnityEngine;
using UnityEngine.AI;

namespace Buddyco
{
    public class NPCController : Character, IMessageReceiver
    {

        public UnitData npcUnitData;
        public List<GameObject> npcColors = new List<GameObject>();
        [SerializeField] private GameObject dropItem;

        public NavMeshAgent agent;
        public float followDistance = 1.0f;
        public MeleeAttack meleeAttack;
        public float knockbackStrength;

        public INPCState currentState;
        private PlayerController player;
        private NPCController m_Controller;
        private Animator m_Animator;
        private Damageable m_Damageable;
        private CharacterController controller;
        public SkinnedMeshRenderer skinnedMeshRenderer;
        private Material[] originalMaterials; // 원본 머티리얼 (Opaque)
        private Material material; // 추가: 현재 사용 중인 머티리얼


        public RandomAudioPlayer emoteDeathPlayer;
        public RandomAudioPlayer emoteHurtPlayer;
        public RandomAudioPlayer emoteAttackPlayer;
        public RandomAudioPlayer startCombatPlayer;
        public RandomAudioPlayer endCombatPlayer;

        public static readonly int hashAttack = Animator.StringToHash("Attack");
        public static readonly int hashIdleState = Animator.StringToHash("Idle");
        public static readonly int hashMoveState = Animator.StringToHash("Move");
        public static readonly int NPCLayer = 7;
        public static readonly int EnemyLayer = 10;

        public PlayerController Player => player;
        public Animator Animator => m_Animator;
        public NPCController Controller => m_Controller;
        public NPCController(PlayerController player)
        {
            this.player = player;
        }

        public override UnitData GetUnitData()
        {
            return npcUnitData;
        }

        protected override void Start()
        {
            base.Start();

            if (PlayerController.instance != null)
                player = PlayerController.instance;

            m_Animator = GetComponentInChildren<Animator>();
            agent = GetComponent<NavMeshAgent>();
            controller = GetComponent<CharacterController>();
            skinnedMeshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();

            originalMaterials = skinnedMeshRenderer.materials; // 원본 저장

            // 추가: 현재 머티리얼과 원본 색상 초기화
            material = skinnedMeshRenderer.material;
            ChangeState(new NPCIdleState(player, followDistance));
        }

        void Update()
        {
            currentState.UpdateState(this);
        }

        void OnEnable()
        {
            meleeAttack = GetComponentInChildren<MeleeAttack>();
            m_Damageable = GetComponent<Damageable>();
            m_Controller = GetComponentInChildren<NPCController>();
            meleeAttack.SetOwner(gameObject);
            m_Damageable.onDamageMessageReceivers.Add(this);
            gameObject.layer = NPCLayer;
        }

        void OnDisable()
        {
            m_Damageable.onDamageMessageReceivers.Remove(this);
            UIManager.instance.currentCombatNPC = null;
        }

        void Reset()
        {
            meleeAttack = GetComponentInChildren<MeleeAttack>();
        }

        public void ChangeState(INPCState newState)
        {
            currentState?.ExitState(this);

            currentState = newState;
            currentState.EnterState(this);
        }

        public void Death(Damageable.DamageMessage msg)
        {
            EndCombatAudio();
            // 상태 변경
            m_Animator.enabled = false;
            controller.enabled = false;

            DiePlayAudio();

            GetComponent<BoxCollider>().enabled = false;
            agent.isStopped = true;
            agent.SetDestination(transform.position);

            ChangeState(new NPCIdleState(player, followDistance));

            // 체력바 비활성화
            UIManager.instance.interactableHealthSlider.gameObject.SetActive(false);

            // 퀘스트 마커 오브젝트 비활성화
            Transform questMark = transform.Find("Quest Mark");
            if (questMark != null) { questMark.gameObject.SetActive(false); }

            // attackPoint 오브젝트 비활성화
            Transform attackPoint = transform.Find("AttackPoint");
            if (attackPoint != null) { attackPoint.gameObject.SetActive(false); }

            // 1. Opaque → Transparent로 전환
            Material[] transparentMaterials = new Material[originalMaterials.Length];
            for (int i = 0; i < originalMaterials.Length; i++)
            {
                transparentMaterials[i] = new Material(originalMaterials[i]);
                transparentMaterials[i].SetFloat("_Surface", 1); // 0=Opaque, 1=Transparent (URP)
                transparentMaterials[i].SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                transparentMaterials[i].SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                transparentMaterials[i].EnableKeyword("_ALPHABLEND_ON");
                transparentMaterials[i].renderQueue = 3000; // Transparent 렌더 큐
            }
            skinnedMeshRenderer.materials = transparentMaterials;

            // 2. 투명화 코루틴 시작
            StartCoroutine(FadeOutAndDisable());
        }

        private IEnumerator FadeOutAndDisable()
        {
            float fadeTime = 3.0f;
            float elapsedTime = 0f;
            Material[] currentMaterials = skinnedMeshRenderer.materials;

            while (elapsedTime < fadeTime)
            {
                elapsedTime += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeTime);

                // 모든 머티리얼의 Alpha 조정
                foreach (var mat in currentMaterials)
                {
                    mat.color = new Color(mat.color.r, mat.color.g, mat.color.b, alpha);
                }

                yield return null;
            }

            // 3. 오브젝트 비활성화 (필요시 원래 머티리얼로 복원)
            gameObject.SetActive(false);
        }

        public void UpdateSkinnedMeshRenderer(SkinnedMeshRenderer newRenderer)
        {
            // 현재 Emission 상태 저장
            Color currentEmission = Color.black;
            if (skinnedMeshRenderer != null && material != null && material.HasProperty("_EmissionColor"))
            {
                currentEmission = material.GetColor("_EmissionColor");
            }

            skinnedMeshRenderer = newRenderer;
            material = skinnedMeshRenderer.material;

            // Emission 프로퍼티 복원
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", currentEmission);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
        }

        public void UpdateAnimator(Animator newAnimator)
        {
            m_Animator = newAnimator;
            
            // 애니메이터 파라미터 복원
            if (currentState != null)
            {
                currentState.EnterState(this);
            }
        }

        public void ApplyDamage(Damageable.DamageMessage msg)
        {
            // 피해 방향 계산
            float verticalDot = Vector3.Dot(Vector3.up, msg.direction);
            float horizontalDot = Vector3.Dot(transform.right, msg.direction);

            // 넉백 방향 계산
            Vector3 pushForce = transform.position - msg.damageSource;
            pushForce.y = 0f; // 수직 방향을 0으로 설정 (수평만 고려)

            HurtPlayAudio();

            // 넉백 강도
            Vector3 knockbackMovement = pushForce.normalized * knockbackStrength;

            // NavMeshAgent를 이용해 넉백을 적용하기 전에 내비게이션 비활성화
            if (agent != null)
            {
                // NavMeshAgent의 이동을 잠시 비활성화
                agent.isStopped = true;

                // 넉백 처리
                StartCoroutine(ApplyKnockback(knockbackMovement));
            }
        }

        private IEnumerator ApplyKnockback(Vector3 knockbackMovement)
        {
            float knockbackDuration = 0.3f;  // 넉백 지속 시간
            float elapsedTime = 0f;

            // 넉백을 위해 CharacterController로 밀어내기
            if (controller != null)
            {
                while (elapsedTime < knockbackDuration)
                {
                    // 넉백 효과 적용
                    controller.Move(knockbackMovement * Time.deltaTime);
                    elapsedTime += Time.deltaTime;

                    yield return null;
                }
            }

            // 넉백 후 NavMeshAgent 이동 재개
            if (agent != null)
            {
                agent.isStopped = false; // 이동을 다시 활성화
            }
        }

        public void OnReceiveMessage(MessageType type, object sender, object msg)
        {
            switch (type)
            {
                case Message.MessageType.DEAD:
                    Death((Damageable.DamageMessage)msg);

                    // enemyHealthBar.gameObject.SetActive(false);
                    Instantiate(dropItem, transform.position + transform.up * 0.5f, Quaternion.identity);
                    PlayerController.instance.GetUnitData().unitPropensity -= 3;
                    
                    break;
                case Message.MessageType.DAMAGED:
                    ApplyDamage((Damageable.DamageMessage)msg);
                    break;
                default:
                    break;
            }
        }

        public bool IsInCombat()
        {
            return currentState is NPCCombatState;
        }

        public void StartCombat()
        {
            StartCombatAudio();
            ChangeState(new NPCCombatState(player, followDistance));
        }

        public void AttackBegin()
        {
            AttackPlayAudio();
            meleeAttack.BeginAttack(false);
        }

        public void AttackEnd()
        {
            meleeAttack.EndAttack();
        }

        public void AttackPlayAudio()
        {
            emoteAttackPlayer?.PlayRandomClip();
        }
        public void HurtPlayAudio()
        {
            emoteHurtPlayer?.PlayRandomClip();
        }
        public void DiePlayAudio()
        {
            emoteDeathPlayer?.PlayRandomClip();
        }
        public void StartCombatAudio()
        {
            startCombatPlayer.PlayRandomClip();
        }
        public void EndCombatAudio()
        {
            endCombatPlayer.PlayRandomClip();
        }
    }
}