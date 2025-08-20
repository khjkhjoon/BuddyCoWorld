using System.Collections;
using System.Collections.Generic;
using Buddyco.Message;
using UnityEngine;
using UnityEngine.AI;

namespace Buddyco
{
    public class Boss : Character, IMessageReceiver
    {
        public UnitData enemyUnitData;

        public PlayerController player;

        public NavMeshAgent agent;
        public Transform target;
        public Transform fireStartPoint;
        public GameObject FirePrefab;

        public float gravity = -20f;
        public float knockbackStrength;
        public float duration = 2;

        public bool setGravity { get; set; } = true;
        public bool needStun { get; set; } = false;

        private IBossAttack currentAttack;
        private Animator m_Animator;
        private CharacterController m_Controller;
        private Damageable m_Damageable;
        private MeleeAttack meleeAttack;
        private bool m_IsGrounded = true;
        private Vector3 velocity;
        private bool isAttackFinished = false;

        public FireballAttack fireballAttack = new FireballAttack();
        public ChargeAttack chargeAttack = new ChargeAttack();
        public StunStrategy stunStrategy = new StunStrategy();
        public SpinAttack spinAttack = new SpinAttack();

        private Queue<GameObject> firePool = new Queue<GameObject>();

        public RandomAudioPlayer emoteAttackPlayer;
        public RandomAudioPlayer emoteDeathPlayer;
        public RandomAudioPlayer emoteHurtPlayer;

        public readonly int m_HashJump = Animator.StringToHash("Jump");
        public readonly int m_HashMove = Animator.StringToHash("Move");
        public readonly int m_HashHurt = Animator.StringToHash("Hurt");
        public readonly int m_HashAttack = Animator.StringToHash("Attack");
        public readonly int m_HashGrounded = Animator.StringToHash("Grounded");
        public readonly int m_HashCharge = Animator.StringToHash("Charge");
        public readonly int m_AttackEnd = Animator.StringToHash("AttackEnd");
        public readonly int m_Stun = Animator.StringToHash("Stun");
        public readonly int m_HashSpin = Animator.StringToHash("Spin");

        public CharacterController _Controller
        {
            get { return m_Controller; }
            private set { m_Controller = value; }
        }

        [SerializeField]
        public Queue<GameObject> GetFirePool()
        {
            return firePool;
        }

        protected override void Start()
        {
            base.Start();
            player = PlayerController.instance;
            m_Animator = GetComponent<Animator>();
            m_Controller = GetComponent<CharacterController>();
            agent = GetComponent<NavMeshAgent>();
            agent.enabled = true;

            SetAttackStrategy(chargeAttack);
        }

        void Update()
        {
            currentAttack.UpdateAttack(this);
            ApplyGravity();
            UpdateGroundedStatus();
            RotateTowardsPlayer();
            PropensityObserver(player.isGood);
        }

        void OnEnable()
        {
            meleeAttack = GetComponentInChildren<MeleeAttack>();
            m_Damageable = GetComponent<Damageable>();
            meleeAttack.SetOwner(gameObject);
            m_Damageable.onDamageMessageReceivers.Add(this);
        }

        void OnDisable()
        {
            m_Damageable.onDamageMessageReceivers.Remove(this);
        }

        private void RotateTowardsPlayer()
        {
            if (player != null && currentAttack != chargeAttack && currentAttack != stunStrategy)   
            {
                Vector3 direction = player.transform.position - transform.position;
                direction.y = 0f; // Y축 회전을 방지하여 수평 회전만 수행
                if (direction != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f); // 부드러운 회전
                }
            }
        }

        private void UpdateGroundedStatus()
        {
            RaycastHit hit;
            float checkDistance = 0.2f; // 캐릭터의 Collider 아래 체크할 거리
            bool rayHit = Physics.Raycast(transform.position, Vector3.down, out hit, checkDistance);

            m_IsGrounded = rayHit; // Raycast가 바닥에 닿았으면 true
            m_Animator.SetBool(m_HashGrounded, m_IsGrounded);
        }

        private void ApplyGravity()
        {
            if (!m_Controller.enabled || !setGravity) return; // 컨트롤러가 비활성화 상태라면 중력 적용하지 않음

            if (setGravity == true) 
            {
                if (m_Controller.isGrounded && velocity.y < 0)
                {
                    velocity.y = -2f; // 지면에 닿으면 속도를 초기화
                }

                velocity.y += gravity * Time.deltaTime; // 중력 적용
                m_Controller.Move(velocity * Time.deltaTime); // 캐릭터 움직이기
            }
        }

        public override UnitData GetUnitData()
        {
            return enemyUnitData;
        }

        public void PropensityObserver(bool player)
        {
            if (player) { enemyUnitData.unitPropensity = -1; }
            else { enemyUnitData.unitPropensity = 1; }
        }

        public void SetAttackStrategy(IBossAttack newAttack)
        {
            if (currentAttack == newAttack)
            {
                return;
            }
            currentAttack = newAttack;
        }

        public void StartAttack()
        {
            m_Animator.ResetTrigger(m_AttackEnd);
            if (currentAttack != null)
            {
                isAttackFinished = false; // 공격 시작 시 false
                currentAttack.ExecuteAttack(this);
            }
        }

        public void FinishAttack()
        {
            m_Animator.ResetTrigger(m_HashAttack);
            m_Animator.ResetTrigger(m_HashCharge);

            _Controller.enabled = true;
            setGravity = true;
            isAttackFinished = true; // 공격이 완료되었을 때 true로 변경
        }

        public bool IsAttackFinished()
        {
            return isAttackFinished; // 공격이 끝났는지 확인하는 메서드
        }

        public void PlayAnimation(int animationHash, bool? boolValue = null)
        {
            if(animationHash == m_HashAttack)
            {
                m_Animator.SetTrigger(m_HashAttack);
            }

            if (animationHash == m_HashGrounded)
            {
                m_Animator.SetBool(m_HashGrounded, m_IsGrounded);
            }

            if(animationHash == m_HashCharge)
            {
                m_Animator.SetTrigger(m_HashCharge);
            }

            if(animationHash == m_AttackEnd)
            {
                m_Animator.SetTrigger(m_AttackEnd);
            }

            if(animationHash == m_Stun&& boolValue.HasValue)
            {
                m_Animator.SetBool(m_Stun, boolValue.Value);
            }

            if (animationHash == m_HashSpin)
            {
                m_Animator.SetTrigger(m_HashSpin);
            }
        }

        void EquipMeleeAttack(bool equip)
        {
            meleeAttack.gameObject.SetActive(equip);

            if (!equip)
            {
                m_Animator.ResetTrigger(m_HashAttack);
                m_Animator.ResetTrigger(m_HashCharge);
            }
        }

        public void AttackBegin()
        {
            AttackPlayAudio();
            EquipMeleeAttack(true);
            meleeAttack.BeginAttack(false);
        }

        public void AttackEnd()
        {
            EquipMeleeAttack(false);
            meleeAttack.EndAttack();
        }

        public void MeleeAttackStart()
        {
            AttackBegin();
        }

        public void MeleeAttackEnd()
        {
            AttackEnd();
        }

        public void ReleaseControl()
        {
            setGravity = false;
            _Controller.enabled = false;
        }

        public void GainControl()
        {
            setGravity = true;
            _Controller.enabled = true;
        }

        public void Death(Damageable.DamageMessage msg)
        {
            DiePlayAudio();

            // 체력바 비활성화
            UIManager.instance.interactableHealthSlider.gameObject.SetActive(false);

            DeathPositon();

            StartCoroutine(DeactivateCoroutine());
        }

        IEnumerator DeactivateCoroutine()
        {
            yield return new WaitForSeconds(2f);
            this.gameObject.SetActive(false);
        }

        public void DeathPositon()
        {
            setGravity = false;
            _Controller.enabled = false;
            transform.rotation = Quaternion.Euler(-90f, transform.rotation.eulerAngles.y, 0f);
            transform.position = transform.position + Vector3.up * 0.5f;
            m_Animator.enabled = false;
        }

        public void ApplyDamage(Damageable.DamageMessage msg)
        {
            HurtPlayAudio();
            m_Animator.SetTrigger(m_HashHurt);
        }

        public void OnReceiveMessage(MessageType type, object sender, object msg)
        {
            switch (type)
            {
                case Message.MessageType.DEAD:
                    Death((Damageable.DamageMessage)msg);
                    GameManager.instance.hasPlayedBossKill = true;

                    CutSceneManager cutscene = CutSceneManager.instance;

                    if (cutscene != null)
                    {
                        cutscene.playableDirector.Play(cutscene.timelineAssets[1]);

                        UIManager.instance.UIDeActivate();

                        if (PlayerController.instance != null)
                            PlayerController.instance.SetInputBlock(true);

                        cutscene.StartCoroutine(cutscene.PlayBossKillCutscene());
                    }
                    else
                    {
                        Debug.LogError("CutSceneManager 인스턴스를 찾을 수 없습니다!");
                    }
                    break;

                case Message.MessageType.DAMAGED:
                    ApplyDamage((Damageable.DamageMessage)msg);
                    break;

                default:
                    break;
            }
        }
        
        // 사운드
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

    }
}