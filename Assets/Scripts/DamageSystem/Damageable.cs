using Buddyco.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Buddyco
{

    public class Damageable : MonoBehaviour
    {

        public UnityEvent OnDeath, OnReceiveDamage, OnHitWhileInvulnerable, OnBecomeVulnerable, OnResetDamage;
        
        public int maxHitPoints = 1;
        [Tooltip("Time that this gameObject is invulnerable for, after receiving damage.")]
        public float invulnerabiltyTime;

        [Tooltip("The angle from the which that damageable is hitable. Always in the world XZ plane, with the forward being rotate by hitForwardRoation")]
        [Range(0.0f, 360.0f)]
        public float hitAngle = 360.0f;
        [Tooltip("Allow to rotate the world forward vector of the damageable used to define the hitAngle zone")]
        [Range(0.0f, 360.0f)]
        [FormerlySerializedAs("hitForwardRoation")]
        public float hitForwardRotation = 360.0f;

        [Tooltip("When this gameObject is damaged, these other gameObjects are notified.")]
        [EnforceType(typeof(Message.IMessageReceiver))]
        public List<MonoBehaviour> onDamageMessageReceivers;

        public float m_timeSinceLastHit = 0.0f;
        protected Collider m_Collider;

        public System.Action schedule;
        private UnitData m_OwnerUnitData;

        private List<Renderer> renderers = new List<Renderer>();
        private List<Material[]> materialInstances = new List<Material[]>();
        private List<Color[]> originalColors = new List<Color[]>();

        public Color damageColor = Color.red;
        public float flashDuration = 0.5f;

        public int MaxHitPoints => maxHitPoints;
        public bool isInvulnerable { get; set; }
        public int currentHitPoints { get; set; }

        public struct DamageMessage
        {
            public MonoBehaviour damager;
            public int amount;
            public Vector3 direction;
            public Vector3 damageSource;
            public bool throwing;
            public bool stopCamera;
        }

        void Start()
        {
            renderers.AddRange(GetComponentsInChildren<SkinnedMeshRenderer>());
            renderers.AddRange(GetComponentsInChildren<MeshRenderer>());

            foreach (var renderer in renderers)
            {
                if (renderer == null) continue;

                Material[] originalMats = renderer.sharedMaterials;
                Material[] instanceMats = new Material[originalMats.Length];
                Color[] colors = new Color[originalMats.Length];

                for (int i = 0; i < originalMats.Length; i++)
                {
                    instanceMats[i] = new Material(originalMats[i]);
                    instanceMats[i].renderQueue = 2450;
                    colors[i] = instanceMats[i].HasProperty("_Color") ? 
                               instanceMats[i].color : Color.white;
                }

                renderer.materials = instanceMats; // 여기서만 적용!
                materialInstances.Add(instanceMats);
                originalColors.Add(colors);
            }

            SetOwner();
            ResetDamage();
            m_Collider = GetComponent<Collider>();
        }

        void Update()
        {

            if (isInvulnerable)  // 무적 상태인지 확인
            {
                m_timeSinceLastHit += Time.deltaTime;  // 경과 시간 누적
                if (m_timeSinceLastHit > invulnerabiltyTime)  // 무적 시간이 초과되면
                {
                    m_timeSinceLastHit = 0.0f;  // 타이머 초기화
                    isInvulnerable = false;  // 무적 상태 해제
                    OnBecomeVulnerable.Invoke();  // 무적 해제 이벤트 호출
                }
            }
        }

        public void SetOwner()
        {
            Character character = gameObject.GetComponent<Character>();

            if (character != null && character.GetUnitData() != null)
            {
                m_OwnerUnitData = character.GetUnitData();
                maxHitPoints = m_OwnerUnitData.maxHealth;
            }
        }

        public void ResetDamage()
        {
            currentHitPoints = maxHitPoints;
            isInvulnerable = false;
            m_timeSinceLastHit = 0.0f;
            OnResetDamage.Invoke();
        }

        public void SetColliderState(bool enabled)
        {
            m_Collider.enabled = enabled;
        }

        public void ApplyDamage(DamageMessage data)
        {
            if (currentHitPoints <= 0)
            {
                return;
            }

            if (isInvulnerable)
            {
                OnHitWhileInvulnerable.Invoke();
                return;
            }

            Vector3 forward = Quaternion.AngleAxis(hitForwardRotation, transform.up) * transform.forward;
            // 공격자 위치와 대상 위치의 방향 벡터 계산
            Vector3 positionToDamager = data.damageSource - transform.position;
            positionToDamager -= transform.up * Vector3.Dot(transform.up, positionToDamager);

            // 피격 각도 확인
            if (Vector3.Angle(forward, positionToDamager) > hitAngle * 0.5f)
                return;

            isInvulnerable = true;
            StartCoroutine(FlashRed());

            // 공격자의 공격력 적용
            if (data.damager is Character attacker)
            {
                UnitData attackerData = attacker.GetUnitData();
                if (attackerData != null)
                {
                    data.amount = attackerData.Damage; // 공격자의 공격력 사용
                }
            }

            currentHitPoints -= data.amount;

            bool isDead = currentHitPoints <= 0;

            if (isDead)
                schedule += OnDeath.Invoke;
            else
                OnReceiveDamage.Invoke();

            var messageType = isDead ? MessageType.DEAD : MessageType.DAMAGED;

            for (var i = 0; i < onDamageMessageReceivers.Count; ++i)
            {
                var receiver = onDamageMessageReceivers[i] as IMessageReceiver;
                if (receiver != null)
                {
                    receiver.OnReceiveMessage(messageType, this, data);
                }
            }

            // 데미지 텍스트 표시
            ShowDamageText(data.amount, transform.position + Vector3.up * 2f);
        }

        private void ShowDamageText(int damage, Vector3 position)
        {
            var damageText = DamageTextPool.Instance.GetDamageText();
            bool isPlayerAttack = false;

            PlayerController attacker = GetComponent<PlayerController>();
            if (attacker != null && attacker.isPlayer && damage > 0)
            {
                isPlayerAttack = true;
            }
            damageText.Initialize(Mathf.Abs(damage), position, isPlayerAttack);
        }

        void LateUpdate()
        {
            if (schedule != null)
            {
                schedule();
                schedule = null;
            }
        }

        private IEnumerator FlashRed()
        {
            // 모든 렌더러에 Emission 효과 적용
            foreach (var renderer in renderers)
            {
                if (renderer == null) continue;
                
                foreach (var mat in renderer.materials)
                {
                    if (mat.HasProperty("_EmissionColor"))
                    {
                        mat.EnableKeyword("_EMISSION");
                        mat.SetColor("_EmissionColor", damageColor * Mathf.LinearToGammaSpace(5.0f)); // 밝은 빨간색 발광
                    }
                }
            }

            yield return new WaitForSeconds(flashDuration);

            // Emission 효과 원복
            foreach (var renderer in renderers)
            {
                if (renderer == null) continue;
                
                foreach (var mat in renderer.materials)
                {
                    if (mat.HasProperty("_EmissionColor"))
                    {
                        mat.SetColor("_EmissionColor", Color.black);
                        mat.DisableKeyword("_EMISSION");
                    }
                }
            }
        }

        public void RefreshRenderers()
        {
            renderers.Clear();
            materialInstances.Clear();
            originalColors.Clear();

            renderers.AddRange(GetComponentsInChildren<SkinnedMeshRenderer>());
            renderers.AddRange(GetComponentsInChildren<MeshRenderer>());

            foreach (var renderer in renderers)
            {
                if (renderer == null) continue;

                Material[] originalMats = renderer.sharedMaterials;
                Material[] instanceMats = new Material[originalMats.Length];
                Color[] colors = new Color[originalMats.Length];

                for (int i = 0; i < originalMats.Length; i++)
                {
                    instanceMats[i] = new Material(originalMats[i]);
                    instanceMats[i].renderQueue = 2450;
                    colors[i] = instanceMats[i].HasProperty("_Color") ? originalMats[i].color : Color.white;
                }

                renderer.materials = instanceMats;
                materialInstances.Add(instanceMats);
                originalColors.Add(colors);
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Vector3 forward = Quaternion.AngleAxis(hitForwardRotation, transform.up) * transform.forward;

            if (Event.current.type == EventType.Repaint)
            {
                UnityEditor.Handles.color = Color.blue;
                UnityEditor.Handles.ArrowHandleCap(0, transform.position, Quaternion.LookRotation(forward), 1.0f, EventType.Repaint);
            }

            UnityEditor.Handles.color = new Color(1.0f, 0.0f, 0.0f, 0.5f);
            forward = Quaternion.AngleAxis(-hitAngle * 0.5f, transform.up) * forward;
            UnityEditor.Handles.DrawSolidArc(transform.position, transform.up, forward, hitAngle, 1.0f);
        }
#endif
    }
}