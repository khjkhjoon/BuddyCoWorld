using Buddyco.Message;
using System.Collections;
using UnityEngine;

namespace Buddyco
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(Animator))]
    public class PlayerController : Character, IMessageReceiver
    {

        protected static PlayerController s_Instance;
        public static PlayerController instance { get { return s_Instance; } }

        public bool respawning { get { return m_Respawning; } }

        public float maxForwardSpeed = 8f;  //최대 이동 속도
        public float gravity = 20f;         //중력의 세기
        public float jumpSpeed = 10f;       //점프 속도
        public float minTurnSpeed = 400f;   //최소 회전 속도
        public float maxTurnSpeed = 1200f;  //최대 회전 속도
        public float idleTimeout = 5f;      //대기 애니메이션 전환 시간
        public bool canAttack;              //공격 가능 여부
        public float knockbackStrength;     //넉백 거리

        public float temperature; // 체온
        public int health; // 체력
        public bool isGood; // 명성) 선 true, 악 false
        public bool isDead;
        public bool isTalk;
        public bool isGathering; // 채집 중
        public bool isGatheringCancelled; // 채집 취소
        public bool isUsed = false; //아이템 사용

        public bool isPlayer => gameObject.CompareTag("Player");
        public bool gravityEnabled = true;
        private Vector3 startPosition; // 채집 시작 포지션
        [HideInInspector]
        public Gatherable targetGatherable;

        public int coin; // 코인emoteHurtPlayer

        public int baseDamage = 5; // 기본 공격력 저장
        public int addDamage; // 추가 공격력
        public int maxDamage = 20; // 최대 공격력

        public float baseMoveSpeed = 3; // 기본 이동 속도 저장
        public int addMoveSpeed; // 추가 이동속도
        public int maxMoveSpeed = 6; // 최대 이동속도

        [SerializeField] GameObject[] weapons;

        public ThirdPersonCam cameraSettings;
        public MeleeAttack meleeAttack;

        public RandomAudioPlayer moveAudioPlayer;
        public RandomAudioPlayer emoteDeathPlayer;
        public RandomAudioPlayer emoteHurtPlayer;
        public RandomAudioPlayer emoteAttackPlayer;
        public RandomAudioPlayer emoteJumpPlayer;
        public RandomAudioPlayer emoteEatPlayer;
        [SerializeField] private AudioInteractManager audioInteractManager;

        [SerializeField] private UnitData playerUnitData;

        protected PlayerInput m_Input;
        protected Animator m_Animator;
        protected CharacterController m_CharCtrl;
        protected Material m_CurrentWalkingSurface;              //현재 바닥의 Material
        protected Collider[] m_OverlapResult = new Collider[8];  //주변 적 감지
        protected Quaternion m_TargetRotation;                   //목표 회전 값
        protected Damageable m_Damageable;
        protected Renderer[] m_Renderers;
        protected AnimatorStateInfo m_CurrentStateInfo;    // Information about the base layer of the animator cached.
        protected AnimatorStateInfo m_NextStateInfo;
        protected bool m_IsAnimatorTransitioning;
        protected AnimatorStateInfo m_PreviousCurrentStateInfo;    // Information about the base layer of the animator from last frame.
        protected AnimatorStateInfo m_PreviousNextStateInfo;
        protected bool m_PreviousIsAnimatorTransitioning;
        [SerializeField] private float footstepInterval = 0.5f; // 발소리 간격 (초)
        private float footstepTimer = 0f;

        protected float m_DesiredForwardSpeed;
        protected float m_ForwardSpeed;
        protected float m_VerticalSpeed;
        protected float m_AngleDiff;
        protected bool m_Respawning;
        protected float m_IdleTimer;
        protected bool m_InAttack;
        protected bool m_InCombo;
        [SerializeField]
        protected bool m_IsGrounded = true;
        protected bool m_PreviouslyGrounded = true;
        protected bool m_ReadyToJump;

        const float k_AirborneTurnSpeedProportion = 5.4f;
        const float k_GroundedRayDistance = 1f;
        const float k_JumpAbortSpeed = 10f;
        const float k_MinEnemyDotCoeff = 0.2f;
        const float k_InverseOneEighty = 1f / 180f;
        const float k_StickingGravityProportion = 0.3f;
        const float k_GroundAcceleration = 20f;
        const float k_GroundDeceleration = 25f;

        readonly int m_HashForward = Animator.StringToHash("Forward");
        readonly int m_HashDeath = Animator.StringToHash("Death");
        readonly int m_HashTimeoutToIdle = Animator.StringToHash("TimeoutToIdle");
        readonly int m_HashInputDetected = Animator.StringToHash("Input");
        readonly int m_HashAirborneVerticalSpeed = Animator.StringToHash("AirborneVerticalSpeed");
        readonly int m_HashGrounded = Animator.StringToHash("Grounded");
        readonly int m_HashAngleDeltaRad = Animator.StringToHash("AngleDeltaRad");
        readonly int m_HashAttack = Animator.StringToHash("Attack");
        readonly int m_HashStateTime = Animator.StringToHash("StateTime");
        readonly int m_HashAttackStateTime = Animator.StringToHash("AttackStateTime");
        readonly int m_HashHurt = Animator.StringToHash("Hurt");
        readonly int m_HashRespawn = Animator.StringToHash("Respawn");
        readonly int m_HashBlockInput = Animator.StringToHash("BlockInput");
        readonly int m_HashGathering = Animator.StringToHash("IsGathering");
        readonly int m_HashFishing = Animator.StringToHash("IsFishing");
        readonly int m_HashEnding = Animator.StringToHash("Ending");

        protected bool IsMoveInput
        {
            get { return !Mathf.Approximately(m_Input.MoveInput.sqrMagnitude, 0f); }
        }

        public void SetInputBlock(bool block)
        {
            m_Input.playerControllerInputBlocked = block;

            if (m_Animator == null)
            {
                Debug.LogWarning("Animator가 이미 파괴되었거나 존재하지 않습니다.");
                return;
            }

            if (block)
            {
                m_ForwardSpeed = 0f;
                m_Animator.SetFloat(m_HashForward, 0f);
            }
        }

        public void SetMoveForward()
        {
            m_ForwardSpeed = 0f;
            m_Animator.SetFloat(m_HashForward, 1f);
        }

        public void SetCanAttack(bool canAttack)
        {
            this.canAttack = canAttack;
        }

        public override UnitData GetUnitData()
        {
            return playerUnitData;
        }

        #region Unity Default Methods

        void Awake()
        {
            m_Input = GetComponent<PlayerInput>();
            m_Animator = GetComponent<Animator>();
            m_CharCtrl = GetComponent<CharacterController>();

            meleeAttack.SetOwner(gameObject);

            s_Instance = this;

            if (PlayerInstance.instance != null)
            {
                PlayerInstance.instance.RegisterPlayerController(this);
            }
        }

        protected override void Start()
        {
            baseDamage = playerUnitData.Damage; // 시작할 때 기본 공격력 저장
            baseMoveSpeed = playerUnitData.moveSpeed; // 기본 이동 속도 저장
        }

        void Update()
        {
            m_Damageable.currentHitPoints = health;
            m_Damageable.maxHitPoints = playerUnitData.maxHealth;

            // 추가: 대화 중일 때 입력 차단
            if (isTalk)
            {
                m_Input.playerControllerInputBlocked = true;
                m_ForwardSpeed = 0f;
                m_Animator.SetFloat(m_HashForward, 0f); // 이동 애니메이션도 정지
                return;
            }

            playerUnitData.Damage = Mathf.Min(baseDamage + addDamage, maxDamage);
            playerUnitData.moveSpeed = Mathf.Min(baseMoveSpeed + addMoveSpeed, maxMoveSpeed);
            maxForwardSpeed = playerUnitData.moveSpeed; // maxForwardSpeed 실시간 동기화

            m_Animator.SetFloat(m_HashStateTime, Mathf.Repeat(m_Animator.GetCurrentAnimatorStateInfo(1).normalizedTime, 1f));

            isGood = playerUnitData.unitPropensity >= 0; // 명성) 선 true, 악 false

            if(health <= 0)
            {
                Die();
            }
        }

        void FixedUpdate()
        {
            // 대화 중일 때는 공격 및 이동 계산을 하지 않음
            if (isTalk) return;

            if (!gravityEnabled)
            {
                m_Animator.SetFloat(m_HashAirborneVerticalSpeed, 0);
                m_IsGrounded = true;
                m_VerticalSpeed = 0;
                return;
            }

            m_Animator.ResetTrigger(m_HashAttack);

            if (m_Input.Attack && canAttack)
                m_Animator.SetTrigger(m_HashAttack);

            CalculateForwardMovement();
            CalculateVerticalMovement();

            SetTargetRotation();

            if (IsMoveInput)
            {
                UpdateOrientation();

                if (m_IsGrounded)
                {
                    // 이동 중일 때 타이머 누적
                    footstepTimer += Time.fixedDeltaTime;

                    if (footstepTimer >= footstepInterval)
                    {
                        footstepTimer = 0f;
                        MovePlayAudio(); // 발소리 재생
                    }
                }
            }
            else
            {
                footstepTimer = 0f; // 정지 상태면 타이머 리셋
            }

            TimeoutToIdle();

            m_PreviouslyGrounded = m_IsGrounded;

            m_Animator.SetFloat(m_HashAttackStateTime, m_HashStateTime);
        }

        void OnEnable()
        {
            m_Damageable = GetComponent<Damageable>();
            m_Damageable.onDamageMessageReceivers.Add(this);

            m_Damageable.isInvulnerable = true;

            EquipMeleeAttack(false);

            m_Renderers = GetComponentsInChildren<Renderer>();
        }

        void OnDisable()
        {
            m_Damageable.onDamageMessageReceivers.Remove(this);
        }

        void Reset()
        {
            meleeAttack = GetComponentInChildren<MeleeAttack>();

            Transform footStepSource = transform.Find("FootstepSource");
            if (footStepSource != null)
                moveAudioPlayer = footStepSource.GetComponent<RandomAudioPlayer>();
        }

        private void OnTriggerEnter(Collider other)
        {
            CutSceneManager.instance.TryPlayCutscene(other);
        }

        #endregion

        void UpdateInputBlocking()
        {
            bool inputBlocked = m_CurrentStateInfo.tagHash == m_HashBlockInput && !m_IsAnimatorTransitioning;
            inputBlocked |= m_NextStateInfo.tagHash == m_HashBlockInput;
            m_Input.playerControllerInputBlocked = inputBlocked;
        }

        //캐릭터의 이동속도 계산 함수
        void CalculateForwardMovement()
        {
            Vector2 moveInput = m_Input.MoveInput;
            if (moveInput.sqrMagnitude > 1f)
                moveInput.Normalize();

            // 현재 moveSpeed를 기반으로 desired speed 계산
            m_DesiredForwardSpeed = moveInput.magnitude * playerUnitData.moveSpeed;

            float acceleration = IsMoveInput ? k_GroundAcceleration : k_GroundDeceleration;
            m_ForwardSpeed = Mathf.MoveTowards(m_ForwardSpeed, m_DesiredForwardSpeed, acceleration * Time.deltaTime);
            
            m_Animator.SetFloat(m_HashForward, m_ForwardSpeed);
        }

        //캐릭터의 수직 이동 계산 함수
        void CalculateVerticalMovement()
        {
            //점프 버튼이 눌려있지 않고, 땅에 있을 때 점프 준비 상태로 설정.
            if (!m_Input.JumpInput && m_IsGrounded)
            {
                m_ReadyToJump = true;
            }

            if (m_IsGrounded)
            {
                //땅에 붙어 있도록 약간의 중력 적용.
                m_VerticalSpeed = -gravity * k_StickingGravityProportion;

                //점프 조건 확인 후 점프 처리
                if (m_Input.JumpInput && m_ReadyToJump && !m_InCombo)
                {
                    m_VerticalSpeed = jumpSpeed;
                    m_IsGrounded = false;
                    m_ReadyToJump = false;
                }
            }
            else
            {
                //점프 버튼을 떼면 상승 속도를 줄여 더 낮게 점프할 수 있도록 처리.
                if (!m_Input.JumpInput && m_VerticalSpeed > 0.0f)
                {
                    m_VerticalSpeed -= k_JumpAbortSpeed * Time.deltaTime;
                }

                //점프가 거의 끝나가는 시점에서 수직 속도를 0으로 보정.
                if (Mathf.Approximately(m_VerticalSpeed, 0f))
                {
                    m_VerticalSpeed = 0f;
                }

                //공중에서는 중력을 적용하여 떨어지도록 만듦.
                m_VerticalSpeed -= gravity * Time.deltaTime;
            }
        }

        void SetTargetRotation()
        {
            Vector2 moveInput = m_Input.MoveInput;
            Vector3 localMovementDirection = new Vector3(moveInput.x, 0f, moveInput.y).normalized;

            Vector3 forward = Quaternion.Euler(0f, cameraSettings.GetH, 0f) * Vector3.forward;
            forward.y = 0f;
            forward.Normalize();

            Quaternion targetRotation;

            //localMovementDirection가 Vector3.forward와 반대 방향이면
            if (Mathf.Approximately(Vector3.Dot(localMovementDirection, Vector3.forward), -1.0f))
            {
                //캐릭터가 카메라를 향하도록 설정
                targetRotation = Quaternion.LookRotation(-forward);
            }
            else
            {
                Quaternion cameraToInputOffset = Quaternion.FromToRotation(Vector3.forward, localMovementDirection);
                targetRotation = Quaternion.LookRotation(cameraToInputOffset * forward);
            }

            Vector3 resultingForward = targetRotation * Vector3.forward;

            if (m_InAttack)
            {
                Vector3 centre = transform.position + transform.forward * 2.0f + transform.up;
                Vector3 halfExtents = new(3.0f, 1.0f, 2.0f);
                //Enemy라는 레이어 이름을 정수형으로 변환
                int layerMask = 1 << LayerMask.NameToLayer("Enemy");
                int count = Physics.OverlapBoxNonAlloc(centre, halfExtents, m_OverlapResult, targetRotation, layerMask);

                float closestDot = 0.0f;
                Vector3 closestForward = Vector3.zero;
                int closest = -1;

                for (int i = 0; i < count; ++i)
                {
                    Vector3 playerToEnemy = m_OverlapResult[i].transform.position - transform.position;
                    playerToEnemy.y = 0;
                    playerToEnemy.Normalize();

                    float d = Vector3.Dot(resultingForward, playerToEnemy);

                    if (d > k_MinEnemyDotCoeff && d > closestDot)
                    {
                        closestForward = playerToEnemy;
                        closestDot = d;
                        closest = i;
                    }
                }

                //가까운 Enemy가 없을 때 플레이어의 방향을 가장 가까운 적을 향하도록 설정
                if (closest != -1)
                {
                    resultingForward = closestForward;

                    transform.rotation = Quaternion.LookRotation(resultingForward);
                }
            }

            //현재 캐릭터가 바라보는 방향의 Y축 회전 각도를 얻음.
            float angleCurrent = Mathf.Atan2(transform.forward.x, transform.forward.z) * Mathf.Rad2Deg;
            //목표 방향의 Y축 회전 각도
            float targetAngle = Mathf.Atan2(resultingForward.x, resultingForward.z) * Mathf.Rad2Deg;

            //현재 회전과 목표 회전의 차이 계산
            m_AngleDiff = Mathf.DeltaAngle(angleCurrent, targetAngle);
            m_TargetRotation = targetRotation;
        }


        void UpdateOrientation()
        {
            m_Animator.SetFloat(m_HashAngleDeltaRad, m_AngleDiff * Mathf.Deg2Rad);

            Vector3 localInput = new(m_Input.MoveInput.x, 0f, m_Input.MoveInput.y);
            float groundedTurnSpeed = Mathf.Lerp(maxTurnSpeed, minTurnSpeed, m_ForwardSpeed / m_DesiredForwardSpeed);
            float actualTurnSpeed = m_IsGrounded ? groundedTurnSpeed : Vector3.Angle(transform.forward, localInput) * k_InverseOneEighty * k_AirborneTurnSpeedProportion * groundedTurnSpeed;
            m_TargetRotation = Quaternion.RotateTowards(transform.rotation, m_TargetRotation, actualTurnSpeed * Time.deltaTime);

            transform.rotation = m_TargetRotation;
        }

        void TimeoutToIdle()
        {
            bool inputDetected = IsMoveInput || m_Input.Attack || m_Input.JumpInput;
            if (m_IsGrounded && !inputDetected)
            {
                m_IdleTimer += Time.deltaTime;

                if (m_IdleTimer >= idleTimeout)
                {
                    m_IdleTimer = 0f;
                    m_Animator.SetTrigger(m_HashTimeoutToIdle);
                }
            }
            else
            {
                m_IdleTimer = 0f;
                m_Animator.ResetTrigger(m_HashTimeoutToIdle);
            }

            m_Animator.SetBool(m_HashInputDetected, inputDetected);
        }

        //애니메이션에 의한 이동 처리, 캐릭터의 이동 물리적으로 적용 기능 함수
        void OnAnimatorMove()
        {
            Vector3 movement;

            if (m_IsGrounded)
            {
                RaycastHit hit;
                Ray ray = new Ray(transform.position + Vector3.up * k_GroundedRayDistance * 0.5f, -Vector3.up);
                if (Physics.Raycast(ray, out hit, k_GroundedRayDistance, Physics.AllLayers, QueryTriggerInteraction.Ignore))
                {
                    movement = Vector3.ProjectOnPlane(m_Animator.deltaPosition, hit.normal);
                    Renderer groundRenderer = hit.collider.GetComponentInChildren<Renderer>();
                    m_CurrentWalkingSurface = groundRenderer ? groundRenderer.sharedMaterial : null;
                }
                else
                {
                    movement = m_Animator.deltaPosition;
                    m_CurrentWalkingSurface = null;
                }
                
                // 지상 이동 시 moveSpeed 강제 적용
                movement = movement.normalized * (m_ForwardSpeed * Time.deltaTime);
            }
            else
            {
                // 공중 이동
                movement = m_ForwardSpeed * transform.forward * Time.deltaTime;
            }

            m_CharCtrl.transform.rotation *= m_Animator.deltaRotation;
            movement += m_VerticalSpeed * Vector3.up * Time.deltaTime;
            m_CharCtrl.Move(movement);

            m_IsGrounded = m_CharCtrl.isGrounded;

            if (!m_IsGrounded)
                m_Animator.SetFloat(m_HashAirborneVerticalSpeed, m_VerticalSpeed);

            m_Animator.SetBool(m_HashGrounded, m_IsGrounded);
        }

        public void MeleeAttackStart(int throwing = 0)
        {
            EquipMeleeAttack(true);
            AttackPlayAudio();
            meleeAttack.BeginAttack(throwing != 0);
            m_InAttack = true;
        }

        void EquipMeleeAttack(bool equip)
        {
            meleeAttack.gameObject.SetActive(equip);
            m_InAttack = false;
            m_InCombo = equip;

            if (!equip)
                m_Animator.ResetTrigger(m_HashAttack);
        }

        public void MeleeAttackEnd()
        {
            meleeAttack.EndAttack();
            m_InAttack = false;
            EquipMeleeAttack(false);
        }

        public void Respawn()
        {
            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            m_Animator.SetTrigger(m_HashRespawn);
            m_Damageable.ResetDamage();

            yield break;
        }

        public void RespawnFinished()
        {
            isDead = false;
            m_Respawning = false;
            m_Damageable.isInvulnerable = false;

            m_Animator.ResetTrigger(m_HashRespawn);
            m_Animator.SetBool("IsDead", false);
            health = playerUnitData.maxHealth;
            m_Damageable.currentHitPoints = health;
            temperature = 50f;
        }

        void Damaged(Damageable.DamageMessage damageMessage)
        {
            m_Animator.SetTrigger(m_HashHurt);
            HurtPlayAudio();
            m_Damageable.currentHitPoints = health;
            health -= damageMessage.amount;

            if(health <= 0)
            {
                Die();
            }

            Vector3 damageDirection = transform.position - damageMessage.damageSource;
            damageDirection.y = 0f;

            Vector3 knockbackMovement = damageDirection.normalized * knockbackStrength;

            StartCoroutine(ApplyKnockback(knockbackMovement));
        }

        private IEnumerator ApplyKnockback(Vector3 knockbackMovement)
        {
            float knockbackDuration = 0.3f;  // 넉백 지속 시간 (적절하게 조정)
            float elapsedTime = 0f;

            while (elapsedTime < knockbackDuration)
            {
                if (m_CharCtrl != null)
                {
                    m_CharCtrl.Move(knockbackMovement * Time.deltaTime);
                }

                elapsedTime += Time.deltaTime;
                yield return null;
            }
        }

        //플레이어 사망처리 함수
        public void Die()
        {
            if(isDead) return;

            DiePlayAudio();
            // 체력바 비활성화
            UIManager.instance.interactableHealthSlider.gameObject.SetActive(false);

            GameManager.instance.state = GameManager.State.DIE;
            isDead = true;
            health = 0;

            m_Animator.SetTrigger(m_HashDeath);
            m_Animator.SetBool("IsDead", true);
            m_ForwardSpeed = 0f;
            m_VerticalSpeed = 0f;
            m_Respawning = true;
            m_Damageable.isInvulnerable = true;
        }

        public void OnReceiveMessage(MessageType type, object sender, object data)
        {
            switch (type)
            {
                case MessageType.DAMAGED:
                    {
                        Damageable.DamageMessage damageData = (Damageable.DamageMessage)data;
                        Damaged(damageData);
                    }
                    break;
                case MessageType.DEAD:
                    {
                        Die();
                    }
                    break;
            }
        }

        public IEnumerator GatherCoroutine(Gatherable gatherable)
        {
            if (gatherable == null) yield break;

            UIManager.instance.gatheringSlider.gameObject.SetActive(true);

            canAttack = false;
            isGathering = true;
            isGatheringCancelled = false;
            targetGatherable = gatherable; // 현재 상호작용 대상 저장

            // GatherType에 따라 사용할 해시 결정
            int hashToUse;
            string gatheringType;
            switch (targetGatherable.gatherData.gatherType)
            {
                case GatherType.Fishing:
                    hashToUse = m_HashFishing;
                    gatheringType = "낚시";
                    break;
                default:
                    hashToUse = m_HashGathering;
                    gatheringType = "채집";
                    break;
            }
            
            m_Animator.SetBool(hashToUse, true);
            
            weapons[0].SetActive(false);
            weapons[1].SetActive(false);
            
            GatheringAudio(gatheringType);

            startPosition = transform.position;
            float elapsedTime = 0f;
            float gatherTime = gatherable.gatherData.gatherTime;

            while (elapsedTime < gatherTime)
            {
                // 움직이면 채집 취소
                if (Vector3.Distance(startPosition, transform.position) > 0.1f)
                {
                    Debug.Log("채집이 취소되었습니다.");
                    isGatheringCancelled = true;
                    CancelGathering(hashToUse);
                    audioInteractManager.StopClip();
                    yield break;
                }

                elapsedTime += Time.deltaTime;

                // 남은 시간 계산 (올림 처리)
                int newRemainingTime = Mathf.CeilToInt(gatherTime - elapsedTime);
                UIManager.instance.gatheringText.text = $"{newRemainingTime}";

                UIManager.instance.gatheringSlider.value = elapsedTime; // 슬라이더 업데이트
                UIManager.instance.gatheringSlider.maxValue = gatherTime;
                yield return null;
            }

            CompleteGathering(hashToUse);
        }

        private void CompleteGathering(int hashUsed)
        {
            UIManager.instance.gatheringSlider.gameObject.SetActive(false);

            canAttack = true;
            isGathering = false;
            m_Animator.SetBool(hashUsed, false);
            weapons[0].SetActive(true);
            weapons[1].SetActive(true);
            audioInteractManager.StopClip();
        }

        public void CancelGathering(int hashUsed)
        {
            UIManager.instance.gatheringSlider.gameObject.SetActive(false);

            StopAllCoroutines(); // 현재 실행 중인 모든 코루틴 중지
            canAttack = true;
            isGathering = false;
            m_Animator.SetBool(hashUsed, false);
            weapons[0].SetActive(true);
            weapons[1].SetActive(true);
        }

        public IEnumerator InteractionAnimation(float duration)
        {
            // 애니메이션 시작 설정
            isGathering = true;
            isGatheringCancelled = false;
            m_Animator.SetBool(m_HashGathering, true);
            weapons[0].SetActive(false);
            weapons[1].SetActive(false);

            float elapsedTime = 0f;

            while (elapsedTime < duration && !isGatheringCancelled)
            {
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // 애니메이션 종료 처리
            if (!isGatheringCancelled)
            {
                isGathering = false;
                isGatheringCancelled = true;
                m_Animator.SetBool(m_HashGathering, false);
                weapons[0].SetActive(true);
                weapons[1].SetActive(true);
            }
        }

        public IEnumerator EndingAnimation(float duration)
        {
            m_Animator.SetTrigger(m_HashEnding);

            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            m_Animator.ResetTrigger(m_HashEnding);
        }

        void OnApplicationQuit()
        {
            // 게임 종료 시 초기값으로 복원
            playerUnitData.Damage = baseDamage = 5;
            playerUnitData.moveSpeed = baseMoveSpeed = 3;
            playerUnitData.unitPropensity = 1;
            playerUnitData.maxHealth = 100;
            
            #if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(playerUnitData); // 에디터에서 변경사항 저장
            #endif
        }

        public void MovePlayAudio()
        {
            moveAudioPlayer?.PlayRandomClip();
        }

        public void ItemPlayAudio()
        {
            emoteEatPlayer?.PlayRandomClip();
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

        public void GatheringAudio(string gatherType)
        {
            audioInteractManager.PlayClip(gatherType);
        }
    }
}