using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.AI;

namespace Buddyco
{
    [System.Serializable]
    public class FarmModel
    {
        public FarmData friendData; // 연결할 FarmData
        public GameObject friendModel; // 씬에 배치된 친구
    }

    public class FarmManager : MonoBehaviour
    {
        public FarmCollection farmCollection;
        [SerializeField] private List<FarmSlot> slots = new List<FarmSlot>();

        private List<FarmData> friends = new List<FarmData>(); // 중복 추가 가능하도록 변경
        public FarmData CurrentlyActiveFriend; // 활성화 된 친구

        [Header("친구 모델")]
        [SerializeField] private List<FarmModel> friendModels = new List<FarmModel>(); // 씬에 배치된 모델들

        // 친구 추가 (중복 추가 가능)
        public bool AddFriend(FarmData friend)
        {
            if (friend == null) return false;

            // 빈 슬롯이 있는지 확인
            if (GetEmptySlotCount() <= 0) return false;

            friends.Add(friend);
            UpdateUI();
            return true;
        }

        // 친구 풀어주기
        public bool RemoveFriend(FarmData friend)
        {
            if (friend == null || !friends.Contains(friend)) return false;

            // 현재 활성화된 친구인 경우 처리
            if (CurrentlyActiveFriend == friend)
            {
                ActiveSkill activeSkill = FindFirstObjectByType<ActiveSkill>();
                if (activeSkill != null)
                {
                    activeSkill.skillType = SkillType.None; // 스킬 타입 초기화
                    activeSkill.DeactivateSkill();
                }
                CurrentlyActiveFriend = null;
                UpdateActiveModel(); // 모델 즉시 숨김
            }

            friends.Remove(friend);
            UpdateUI();
            return true;
        }

        // 빈 슬롯 개수 확인
        private int GetEmptySlotCount()
        {
            return slots.Count - friends.Count;
        }

        // 모든 슬롯 초기화
        public void ClearAllSlots()
        {
            foreach (FarmSlot slot in slots)
            {
                slot.ClearSlot();
            }
        }

        public void ClearAllFriends()
        {
            friends.Clear(); // 친구 목록 초기화
            CurrentlyActiveFriend = null; // 현재 활성화된 친구 초기화
            
            // 모든 슬롯 초기화
            foreach (var slot in slots)
            {
                slot.ClearSlot();
            }
            
            // 모든 3D 모델 비활성화
            foreach (var model in friendModels)
            {
                if (model.friendModel != null)
                {
                    model.friendModel.SetActive(false);
                }
            }
        }

        // UI 업데이트
        private void UpdateUI()
        {
            ClearAllSlots();

            int i = 0;
            foreach (FarmData friend in friends)
            {
                if (i < slots.Count)
                {
                    slots[i].SetFriend(friend);
                    i++;
                }
                else
                {
                    break;
                }
            }

            // 3D 모델 업데이트
            UpdateActiveModel();
        }

        public void UpdateActiveModel()
        {
            // 모든 모델 비활성화
            foreach (var model in friendModels)
            {
                if(model.friendModel != null) 
                {
                    model.friendModel.SetActive(false);
                }
            }

            // 현재 활성화된 친구 모델만 표시
            if (CurrentlyActiveFriend != null)
            {
                var activeModel = friendModels.Find(m => m.friendData == CurrentlyActiveFriend);
                if (activeModel != null && activeModel.friendModel != null)
                {
                    // NavMesh 위의 적절한 위치로 이동시키기
                    Vector3 safePosition = GetNearestNavMeshPosition(activeModel.friendModel.transform.position);
                    activeModel.friendModel.transform.position = safePosition;

                    activeModel.friendModel.SetActive(true);
                }
            }
        }

        private Vector3 GetNearestNavMeshPosition(Vector3 origin)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(origin, out hit, 5f, NavMesh.AllAreas))
            {
                return hit.position;
            }
            else
            {
                Debug.LogWarning("NavMesh 위치를 찾을 수 없습니다. 원래 위치를 사용합니다.");
                return origin;
            }
        }

        private Vector3 GetClosestPointOnNavMesh(Vector3 origin)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(origin, out hit, 5f, NavMesh.AllAreas))
            {
                return hit.position;
            }
            return origin;
        }

        // 친구 슬롯 하나 얻기
        public FarmSlot GetFriendSlot(FarmData friend)
        {
            foreach (FarmSlot slot in slots)
            {
                if (slot.ContainsFriend(friend))
                {
                    return slot;
                }
            }
            return null;
        }

        public bool IsFarmSlotFull()
        {
            foreach (var slot in FarmSlot.allSlots)
            {
                if (!slot.IsOccupied()) // 비어 있는 슬롯이 있으면 false 반환
                {
                    return false;
                }
            }
            return true; // 모든 슬롯이 채워졌으면 true 반환
        }

        public List<FarmData> GetAllFarmFriends()
        {
            List<FarmData> friends = new List<FarmData>();
            foreach (var slot in FarmSlot.allSlots)
            {
                if (!slot.IsEmpty())
                {
                    friends.Add(slot.currentFriend);
                }
            }
            return friends;
        }

        public void ReapplyAllPassiveSkills()
        {
            try
            {
                ActiveSkill activeSkill = FindFirstObjectByType<ActiveSkill>();
                if (activeSkill == null) return;

                // 임시 리스트 생성 (스레드 안전)
                var allFriends = GetAllFarmFriends().Where(f => f != CurrentlyActiveFriend).ToList();

                // 패시브 스킬 초기화
                foreach (var type in activeSkill.activePassives.Keys.ToList())
                {
                    activeSkill.activePassives[type].Clear();
                }

                // 패시브 스킬 재적용
                foreach (var friend in allFriends)
                {
                    if (friend.passiveSkillType != PassiveSkillType.None)
                    {
                        activeSkill.activePassives[friend.passiveSkillType].Add(friend);
                    }
                }

                activeSkill.UpdateAllPassiveEffects();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"패시브 스킬 재적용 실패: {e.Message}");
            }
        }

        public void SetSlots(List<FarmSlot> slotList)
        {
            this.slots = slotList;
        }

    }
}