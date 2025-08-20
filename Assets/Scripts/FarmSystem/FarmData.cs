using UnityEngine;

namespace Buddyco
{
    [CreateAssetMenu(fileName = "New Friend", menuName = "Farm/Friend")]
    public class FarmData : ScriptableObject
    {
        [Header("기본 정보")]
        public string friendName;                 // 친구 이름
        public string description;                // 친구 설명
        public Sprite friendIcon;                 // 친구 아이콘
        public Sprite buffIcon;                   // 버프 아이콘
        
        [Header("액티브 스킬 세팅")]
        public SkillType skillType;               // 액티브 스킬 타입
        public int activeSkillAmount = 1;         // 액티브 스킬 효과량
        public float activeSkillDuration = 5f;    // 액티브 스킬 지속시간
        public float activeSkillCooltime = 10f;   // 액티브 스킬 쿨타임
        
        [Header("패시브 스킬 세팅")]
        public PassiveSkillType passiveSkillType; // 패시브 스킬 타입
        public int passiveSkillAmount = 1;        // 패시브 스킬 효과량
        public bool isPassiveStackable = true;    // 패시브 효과 중복 적용 여부
    }
}