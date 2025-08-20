using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;


namespace Buddyco
{
    public enum SkillType
    {
        None,
        HealthRegen,
        DamageBoost,
        SpeedBoost,
        EarnCoins
    }

    public enum PassiveSkillType
    {
        None,
        MaxHealthIncrease,
        AdditionalDamage,
        AdditionalMoveSpeed,
        CoinEveryMinute
    }

    public class ActiveSkill : MonoBehaviour
    {
        [SerializeField] private TMP_Text cooldownText;
        [SerializeField] private Image cooldownImage;
        [SerializeField] private float cooldownDuration = 5f;  // 쿨타임 지속 시간
        public SkillType skillType;
        public PassiveSkillType passiveSkillType;
        private FarmManager farmManager;

        private bool isCooldown = false;  // 쿨타임 진행 여부
        private float cooldownTimer = 0f; // 현재 쿨타임 남은 시간

        public bool isSkillActive = false;
        private float skillActiveTimer = 0f;  // 스킬 활성화 시간

        private float healthRegenTimer = 0f;  // 체력 증가 타이머
        private float damageBoostTimer = 0f;  // 공격력 증가 타이머
        private float speedBoostTimer = 0f;  // 이동 속도 증가 타이머
        private float coinTimer = 0f;       // 코인 획득 타이머

        private int originalDamage;  // 원래 공격력
        private int originalMoveSpeed;  // 원래 이동 속도
        private int originalMaxHealth; // 원래 최대 체력
        private int passiveMaxHealthBonus; // 패시브로 추가된 체력 합계

        private bool isPassiveActive = false;
        private bool hasFriend = false; // 친구가 활성화되었는지 여부
        private Coroutine healthRegenCoroutine;

        public Dictionary<PassiveSkillType, List<FarmData>> activePassives = new Dictionary<PassiveSkillType, List<FarmData>>();

        void Start()
        {
            farmManager = FindFirstObjectByType<FarmManager>();

            skillType = SkillType.None;
            passiveSkillType = PassiveSkillType.None;
            cooldownText.text = "";
            cooldownImage.fillAmount = 0f;
            cooldownImage.rectTransform.localScale = new Vector3(-1f, 1f, 1f); // 이미지 반전

            originalDamage = PlayerController.instance.baseDamage;
            originalMoveSpeed = (int)PlayerController.instance.baseMoveSpeed;
            originalMaxHealth = PlayerController.instance.GetUnitData().maxHealth;

            // 패시브 스킬 딕셔너리 초기화
            foreach (PassiveSkillType type in Enum.GetValues(typeof(PassiveSkillType)))
            {
                activePassives[type] = new List<FarmData>();
            }

            // 최초 플레이어 최대 체력 저장 (게임 시작 시 한 번만)
            originalMaxHealth = PlayerController.instance.GetUnitData().maxHealth;
            passiveMaxHealthBonus = 0;
        }

        void Update()
        {
            UIManager.instance.skillType = skillType;

            // 친구가 활성화되면 패시브 스킬 비활성화
            if (hasFriend && isPassiveActive)
            {
                DeactivatePassiveSkill();
            }
            // 친구가 비활성화되고 패시브 스킬이 있다면 다시 활성화
            else if (!hasFriend && !isPassiveActive && passiveSkillType != PassiveSkillType.None)
            {
                ActivatePassiveSkill();
            }
            
            if (Input.GetKeyDown(KeyCode.Z) && !isCooldown)  // Z 키를 눌렀을 때
            {
                ActivateSkill(skillType);  // 스킬 활성화
                ActiveSkillPlayAudio(); // 스킬 활성화 사운드
            }

            if (isCooldown)
            {
                UpdateCooldown();
            }

            if (isSkillActive)
            {
                skillActiveTimer -= Time.deltaTime;  // 스킬 활성화 시간 감소
                HandleSkillEffects();  // 활성화된 스킬의 효과 처리

                if (skillActiveTimer <= 0f)
                {
                    DeactivateSkill();  // 스킬 종료
                }
            }

            // 패시브 스킬 효과 처리 (친구가 없을 때만)
            if (!hasFriend && isPassiveActive)
            {
                HandlePassiveEffects();
            }
        }
        
        // 패시브 스킬 추가
        public void AddPassiveSkill(FarmData friendData)
        {
            if (friendData.passiveSkillType == PassiveSkillType.None) return;
            
            var passives = activePassives[friendData.passiveSkillType];
            if (!friendData.isPassiveStackable && passives.Count > 0) return;
            
            passives.Add(friendData);
            UpdateAllPassiveEffects();
        }

        // 패시브 스킬 제거
        public void RemovePassiveSkill(FarmData friendData)
        {
            if (friendData.passiveSkillType == PassiveSkillType.None) return;
            
            activePassives[friendData.passiveSkillType].Remove(friendData);
            UpdateAllPassiveEffects();
        }

        // 모든 패시브 효과 재계산
        public void UpdateAllPassiveEffects()
        {
            // 초기화
            PlayerController.instance.addDamage = 0;
            PlayerController.instance.addMoveSpeed = 0;
            passiveMaxHealthBonus = 0; // 패시브 체력 보너스 초기화

            // 각 패시브 타입별 효과 적용
            foreach (var kvp in activePassives)
            {
                if (kvp.Value.Count == 0 || kvp.Key == PassiveSkillType.None) continue;

                int totalAmount = 0;
                foreach (var friend in kvp.Value)
                {
                    totalAmount += friend.passiveSkillAmount;
                }
                
                switch (kvp.Key)
                {
                    case PassiveSkillType.MaxHealthIncrease:
                            passiveMaxHealthBonus += totalAmount;
                        break;

                    case PassiveSkillType.AdditionalDamage:
                            PlayerController.instance.addDamage += totalAmount;
                        break;

                    case PassiveSkillType.AdditionalMoveSpeed:
                            PlayerController.instance.addMoveSpeed += totalAmount;
                        break;
                        
                    case PassiveSkillType.CoinEveryMinute:
                        // 코인 효과는 별도 처리
                        break;
                }
            }

            // 체력 최종 적용 (한 번만 계산)
            PlayerController.instance.GetUnitData().maxHealth = originalMaxHealth + passiveMaxHealthBonus;
    
            // 현재 체력이 최대 체력 넘지 않도록
            PlayerController.instance.health = Mathf.Min(PlayerController.instance.health, PlayerController.instance.GetUnitData().maxHealth);
        }

        // 액티브 스킬 활성화 (FarmSlot에서 호출)
        public void ActivateFriendSkill(FarmData friendData)
        {
            if (friendData.skillType == SkillType.None) return;
            
            // 기존 액티브 스킬 종료
            if (isSkillActive) DeactivateSkill();
            
            // 새 스킬 설정
            skillType = friendData.skillType;
            cooldownDuration = friendData.activeSkillCooltime;
            skillActiveTimer = friendData.activeSkillDuration;
            
            // 스킬 효과 적용
            switch (skillType)
            {
                case SkillType.HealthRegen:
                    if(healthRegenCoroutine != null)
                    {
                        StopCoroutine(healthRegenCoroutine);
                        healthRegenCoroutine = StartCoroutine(HealthRegenCoroutine(friendData.activeSkillAmount, friendData.activeSkillDuration));
                    }
                    break;
                    
                case SkillType.DamageBoost:
                    PlayerController.instance.baseDamage += friendData.activeSkillAmount;
                    break;
                    
                case SkillType.SpeedBoost:
                    PlayerController.instance.baseMoveSpeed += friendData.activeSkillAmount;
                    break;
                    
                case SkillType.EarnCoins:
                    PlayerController.instance.coin += friendData.activeSkillAmount;
                    break;
            }
            
            // 친구 활성화 상태 업데이트
            SetFriendActive(true, friendData);
            StartCooldown();
            isSkillActive = true;
        }


        // 친구 상태 설정
        public void SetFriendActive(bool active, FarmData activatedFriend = null)
        {
            hasFriend = active;

            // 활성화된 친구가 있으면 해당 친구의 패시브 스킬만 비활성화
            if (!active && activatedFriend != null)
            {
                // 기존 친구의 패시브 복구
                if (activatedFriend.passiveSkillType != PassiveSkillType.None)
                {
                    AddPassiveSkill(activatedFriend);
                }
            }
            else if (active && activatedFriend != null)
            {
                // 새 친구의 패시브 적용 (기존 패시브 유지)
                if (activatedFriend.passiveSkillType != PassiveSkillType.None)
                {
                    RemovePassiveSkill(activatedFriend); // 활성화 시 패시브 제거
                }
            }

            // 모든 패시브 효과 재계산
            UpdateAllPassiveEffects();
        }

        // 패시브 스킬 효과 처리
        void HandlePassiveEffects()
        {
            switch (passiveSkillType)
            {
                case PassiveSkillType.CoinEveryMinute:
                    coinTimer += Time.deltaTime;
                    if (coinTimer >= 60f)
                    {
                        PlayerController.instance.coin += 1;
                        coinTimer = 0f;
                    }
                    break;
            }
        }

        // 패시브 스킬 활성화
        public void ActivatePassiveSkill()
        {
            if (passiveSkillType == PassiveSkillType.None) return;

            isPassiveActive = true;

            switch (passiveSkillType)
            {
                case PassiveSkillType.MaxHealthIncrease:
                    PlayerController.instance.GetUnitData().maxHealth = originalMaxHealth + GetTotalPassiveAmount(PassiveSkillType.MaxHealthIncrease);
                    PlayerController.instance.health = Mathf.Min(PlayerController.instance.health, PlayerController.instance.GetUnitData().maxHealth);
                    break;
                    
                case PassiveSkillType.AdditionalDamage:
                    PlayerController.instance.addDamage += GetTotalPassiveAmount(PassiveSkillType.AdditionalDamage);
                    break;
                    
                case PassiveSkillType.AdditionalMoveSpeed:
                    PlayerController.instance.addMoveSpeed += GetTotalPassiveAmount(PassiveSkillType.AdditionalMoveSpeed);
                    break;
                    
                case PassiveSkillType.CoinEveryMinute:
                    coinTimer = 0f;
                    break;
            }
        }

        // 패시브 스킬 비활성화
        public void DeactivatePassiveSkill()
        {
            if (!isPassiveActive) return;

            isPassiveActive = false;

            switch (passiveSkillType)
            {
                case PassiveSkillType.MaxHealthIncrease:
                    PlayerController.instance.GetUnitData().maxHealth = originalMaxHealth;
                    if (PlayerController.instance.health >= PlayerController.instance.GetUnitData().maxHealth)
                    {
                        PlayerController.instance.health = PlayerController.instance.GetUnitData().maxHealth;
                    }
                    break;
                    
                case PassiveSkillType.AdditionalDamage:
                    PlayerController.instance.addDamage -= GetTotalPassiveAmount(PassiveSkillType.AdditionalDamage);
                    break;
                    
                case PassiveSkillType.AdditionalMoveSpeed:
                    PlayerController.instance.addMoveSpeed -= GetTotalPassiveAmount(PassiveSkillType.AdditionalMoveSpeed);
                    break;
                    
                case PassiveSkillType.CoinEveryMinute:
                    coinTimer = 0f;
                    break;
            }
        }

        // 해당 타입의 총 패시브 효과량 계산
        private int GetTotalPassiveAmount(PassiveSkillType type)
        {
            if (!activePassives.ContainsKey(type)) return 0;
            
            int total = 0;
            foreach (var friend in activePassives[type])
            {
                total += friend.passiveSkillAmount;
            }
            return total;
        }

        // 패시브 스킬 설정
        public void SetPassiveSkill(PassiveSkillType passiveSkill)
        {
            if (isPassiveActive)
            {
                DeactivatePassiveSkill();
            }

            passiveSkillType = passiveSkill;

            if (!hasFriend)
            {
                ActivatePassiveSkill();
            }
        }


        // 스킬 활성화 처리
        void StartCooldown()
        {
            isCooldown = true;
            cooldownTimer = cooldownDuration;  // 쿨타임 시작 시 타이머 설정
            cooldownText.text = cooldownTimer.ToString("F1");  // 처음 쿨타임 남은 시간 표시
            cooldownImage.fillAmount = 1f;  // Fill Image를 100%로 설정
        }

        // 쿨타임 갱신 처리
        void UpdateCooldown()
        {
            cooldownTimer -= Time.deltaTime;  // 시간 감소
            cooldownText.text = cooldownTimer.ToString("F1");  // 남은 시간 업데이트
            cooldownImage.fillAmount = cooldownTimer / cooldownDuration;  // Fill Amount 업데이트

            if (cooldownTimer <= 0f)
            {
                isCooldown = false;  // 쿨타임 종료
                cooldownText.text = "";  // 쿨타임 종료 후 텍스트 업데이트
                cooldownImage.fillAmount = 0f;  // Fill Image를 0%로 설정
            }
        }

        // 스킬 효과 처리 (각 스킬 타이머 및 효과)
        void HandleSkillEffects()
        {
            if(skillType == SkillType.None) return;

            if (skillType == SkillType.HealthRegen)
            {
                healthRegenTimer -= Time.deltaTime;  // 타이머 감소

                if (healthRegenTimer <= 0f)  // 체력 증가 지속 시간이 끝났을 때
                {
                    healthRegenTimer = 0f;  // 타이머 종료
                }
            }

            if (skillType == SkillType.DamageBoost)
            {
                damageBoostTimer -= Time.deltaTime;  // 타이머 감소

                if (damageBoostTimer <= 0f)  // 공격력 증가 지속 시간이 끝났을 때
                {
                    damageBoostTimer = 0f;  // 타이머 종료
                }
            }

            if (skillType == SkillType.SpeedBoost)
            {
                speedBoostTimer -= Time.deltaTime;  // 타이머 감소

                if (speedBoostTimer <= 0f)  // 이동 속도 증가 지속 시간이 끝났을 때
                {
                    speedBoostTimer = 0f;  // 타이머 종료
                }
            }
        }

        // 스킬 활성화 함수 (각 스킬 별 타이머 초기화)
        public void ActivateSkill(SkillType skill)
        {
            // None 타입이면 스킬 활성화하지 않음
            if(skill == SkillType.None) return;

            // 현재 활성화된 친구의 FarmData 가져오기
            FarmData currentFriend = farmManager.CurrentlyActiveFriend;
            if(currentFriend != null)
            {
                cooldownDuration = currentFriend.activeSkillCooltime; // FarmData에서 설정한 쿨타임 적용
                skillActiveTimer = currentFriend.activeSkillDuration; // FarmData에서 설정한 지속시간 적용
            }
            else
            {
                cooldownDuration = 5f; // 기본값
                skillActiveTimer = 5f; // 기본값
            }

            // 기존 스킬 효과 초기화
            if(isSkillActive)
            {
                DeactivateSkill();
            }

            StartCooldown();
            isSkillActive = true;

            // 원래 스탯 값 저장 (항상 최신 플레이어 스탯에서 가져옴)
            originalDamage = PlayerController.instance.baseDamage;
            originalMoveSpeed = (int)PlayerController.instance.baseMoveSpeed;

            switch (skill)
            {
                case SkillType.HealthRegen:
                    healthRegenTimer = skillActiveTimer;
                    if(currentFriend != null)
                    {
                        healthRegenCoroutine = StartCoroutine(HealthRegenCoroutine(currentFriend.activeSkillAmount, skillActiveTimer));
                    }
                    UIManager.instance.ShowBuffIcon(1, UIManager.instance.healthBoostIcon);
                    StartCoroutine(UIManager.instance.HideBuffIconAfterDuration(1, 5f));
                    break;

                case SkillType.DamageBoost:
                    damageBoostTimer = skillActiveTimer;
                    PlayerController.instance.baseDamage = originalDamage + 1;
                    UIManager.instance.ShowBuffIcon(0, UIManager.instance.powerBoostIcon);
                    StartCoroutine(UIManager.instance.HideBuffIconAfterDuration(0, 5f));
                    break;

                case SkillType.SpeedBoost:
                    speedBoostTimer = skillActiveTimer;
                    PlayerController.instance.baseMoveSpeed = originalMoveSpeed + 1;
                    UIManager.instance.ShowBuffIcon(2, UIManager.instance.speedBoostIcon);
                    StartCoroutine(UIManager.instance.HideBuffIconAfterDuration(2, 5f));
                    break;

                case SkillType.EarnCoins:
                    if(currentFriend != null)
                    {
                        PlayerController.instance.coin += currentFriend.activeSkillAmount;
                    }
                    UIManager.instance.ShowBuffIcon(3, UIManager.instance.coinIcon);
                    StartCoroutine(UIManager.instance.HideBuffIconAfterDuration(3, 5f));
                    break;
            }
        }

        // 스킬 비활성화 함수
        public void DeactivateSkill()
        {
            if(!isSkillActive) return;

            switch (skillType)
            {
                case SkillType.DamageBoost:
                    PlayerController.instance.baseDamage = originalDamage;
                    break;
                case SkillType.SpeedBoost:
                    PlayerController.instance.baseMoveSpeed = originalMoveSpeed;
                    break;
                case SkillType.HealthRegen:
                    if(healthRegenCoroutine != null)
                    {
                        StopCoroutine(healthRegenCoroutine);
                        healthRegenCoroutine = null;
                    }
                    break;
                case SkillType.EarnCoins:
                    break;
            }

            isSkillActive = false;
        }

        // 체력 재생 코루틴
        private IEnumerator HealthRegenCoroutine(int healPerSecond, float duration)
        {
            float timer = 0f;
            isSkillActive = true;
            
            while(timer < duration)
            {
                // 체력 회복 (최대 체력 안 넘게)
                PlayerController.instance.health = Mathf.Min(PlayerController.instance.health + healPerSecond, PlayerController.instance.GetUnitData().maxHealth);
                
                timer += 1f;
                yield return new WaitForSeconds(1f); // 1초 대기
            }
            
            isSkillActive = false;
            healthRegenCoroutine = null;
        }

        public void ActiveSkillPlayAudio()
        {
            this.GetComponent<RandomAudioPlayer>().PlayRandomClip();
        }
    }
}
