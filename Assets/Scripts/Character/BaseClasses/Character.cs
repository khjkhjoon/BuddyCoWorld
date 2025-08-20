using System;
using Buddyco;
using UnityEngine;

public abstract class Character : MonoBehaviour
{
    public event Action<Character> OnBecameEnemy;

    protected int currentHealth;

    protected virtual void Start()
    {
        // 각 캐릭터의 UnitData에서 maxHealth 설정
        UnitData unitData = GetUnitData();
        currentHealth = unitData.maxHealth;

        MeleeAttack attack = GetComponent<MeleeAttack>();
        if (attack != null)
        {
            attack.SetOwner(gameObject);
        }
    }

    public abstract UnitData GetUnitData(); // 자식에서 UnitData를 제공하도록 강제

    public void BecomeEnemy()
    {
        gameObject.layer = 10;
        OnBecameEnemy?.Invoke(this); // 적이 될 때 이벤트 발생
    }
}