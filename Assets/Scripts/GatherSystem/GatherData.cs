using UnityEngine;

namespace Buddyco
{
    public enum GatherType
    {
        Default,
        Fishing
    }

    [CreateAssetMenu(fileName = "New Gatherable", menuName = "Gatherable/GatherData")]
    public class GatherData : ScriptableObject
    {
        public string itemName;
        public float gatherTime = 5f; // 채집시간 5초
        public GameObject dropItem; // 드랍 아이템
        public GatherType gatherType = GatherType.Default;
    }
}