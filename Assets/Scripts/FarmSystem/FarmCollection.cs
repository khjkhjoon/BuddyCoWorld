
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    [CreateAssetMenu(fileName = "New Farm Collection", menuName = "Farm/Collection")]
    public class FarmCollection : ScriptableObject
    {
        public List<FarmData> friends = new List<FarmData>();

        // ID로 아이템 찾기
        public FarmData GetFriend(int id)
        {
            if (id >= 0 && id < friends.Count)
            {
                return friends[id];
            }
            return null;
        }

        // 이름으로 아이템 찾기
        public FarmData GetFriend(string friendName)
        {
            return friends.Find(friend => friend.friendName == friendName);
        }
    }
}