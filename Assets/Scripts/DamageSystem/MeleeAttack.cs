using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    public class MeleeAttack : MonoBehaviour
    {

        [System.Serializable]
        public class AttackPoint
        {
            public float radius;
            public Vector3 offset;
            public Transform attackRoot;

#if UNITY_EDITOR
            //editor only as it's only used in editor to display the path of the attack that is used by the raycast
            [NonSerialized] public List<Vector3> previousPositions = new List<Vector3>();
#endif

        }

        public LayerMask targetLayers;
        public AttackPoint[] attackPoints = new AttackPoint[0];


        protected GameObject m_Owner;
        protected UnitData m_OwnerUnitData;
        protected bool m_IsThrowingHit = false;
        protected bool m_InAttack = false;

        protected Vector3 m_Direction;
        protected static RaycastHit[] s_RaycastHitCache = new RaycastHit[32];
        protected Vector3[] m_PreviousPos = null;

        public bool throwingHit
        {
            get { return m_IsThrowingHit; }
            set { m_IsThrowingHit = value; }
        }

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        private void FixedUpdate()
        {
            if (m_InAttack)
            {

                if (attackPoints.Length == 0)
                {
                    Debug.LogError("No attack points defined!");
                    return;
                }


                for (int i = 0; i < attackPoints.Length; ++i)
                {
                    AttackPoint pts = attackPoints[i];

                    if (pts == null)
                    {
                        Debug.LogError($"AttackPoint {i} is null.");
                        continue; // pts가 null인 경우는 건너뛰고 다음 공격 포인트로 넘어갑니다.
                    }

                    Vector3 worldPos = pts.attackRoot.position + pts.attackRoot.TransformVector(pts.offset);
                    Vector3 attackVector = worldPos - m_PreviousPos[i];


                    if (attackVector.magnitude < 0.001f)
                    {
                        attackVector = Vector3.forward * 0.0001f;
                    }

                    Ray r = new Ray(worldPos, attackVector.normalized);

                    int contacts = Physics.SphereCastNonAlloc(r, pts.radius, s_RaycastHitCache, attackVector.magnitude,
                        ~0,
                        QueryTriggerInteraction.Ignore);

                    if (contacts > 0)
                    {
                        for (int k = 0; k < contacts; ++k)
                        {
                            Collider col = s_RaycastHitCache[k].collider;

                            if (col != null)
                            {

                                if (m_Owner == null)
                                {
                                    Debug.LogError("m_Owner is NULL!");
                                    return;
                                }
                                CheckDamage(col);
                            }
                        }
                    }

                    m_PreviousPos[i] = worldPos;

#if UNITY_EDITOR
                    pts.previousPositions.Add(m_PreviousPos[i]);
#endif
                }
            }
        }

        public void SetOwner(GameObject owner)
        {
            m_Owner = owner;
            Character character = owner.GetComponent<Character>();

            if (character != null && character.GetUnitData() != null)
            {
                m_OwnerUnitData = character.GetUnitData();
            }
        }

        public void BeginAttack(bool throwingAttack)
        {

            throwingHit = throwingAttack;
            m_InAttack = true;

            m_PreviousPos = new Vector3[attackPoints.Length];

            for (int i = 0; i < attackPoints.Length; ++i)
            {
                Vector3 worldPos = attackPoints[i].attackRoot.position +
                                   attackPoints[i].attackRoot.TransformVector(attackPoints[i].offset);
                m_PreviousPos[i] = worldPos;
            }
        }

        public void EndAttack()
        {
            m_InAttack = false;

#if UNITY_EDITOR
            for (int i = 0; i < attackPoints.Length; ++i)
            {
                attackPoints[i].previousPositions.Clear();
            }
#endif
        }

        private bool CheckDamage(Collider other)
        {

            Damageable d = other.GetComponent<Damageable>();
            if (d == null)
            {
                return false;
            }

            if (d.gameObject == m_Owner)
                return true; // 자기 자신 무시

            if ((targetLayers.value & (1 << other.gameObject.layer)) == 0)
            {
                //레이어 없는 타겟은 안 맞음
                return false;
            }

            Damageable.DamageMessage data;

            data.amount = m_OwnerUnitData.Damage;
            data.damager = this;
            data.direction = m_Direction.normalized;
            data.damageSource = m_Owner.transform.position;
            data.throwing = m_IsThrowingHit;
            data.stopCamera = false;

            d.ApplyDamage(data);

            return true;
        }
    }
}