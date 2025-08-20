using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

namespace Buddyco
{
    public class FarmSlot : MonoBehaviour
    {
        private FarmManager farmManager;
        private static FarmSlot selectedSlot; // 현재 선택된 슬롯을 저장
        public static List<FarmSlot> allSlots = new List<FarmSlot>(); // 모든 슬롯 관리

        [SerializeField] private Image buffIconImage;
        [SerializeField] private Image friendIconImage;
        [SerializeField] private TextMeshProUGUI friendNameText;
        public FarmData currentFriend;
        
        private Button activateButton; // 활성화 버튼
        private Button releaseButton; // 풀어주기 버튼

        [SerializeField] private Image slotBackground; // 슬롯의 배경 이미지
        

        private void Awake()
        {
            farmManager = FindFirstObjectByType<FarmManager>();
            
            // 하이라키 순서를 유지하기 위해 오브젝트 순서대로 정렬
            if (!allSlots.Contains(this))
            {
                allSlots.Add(this);
                allSlots.Sort((a, b) => a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex())); 
            }
        }

        private void OnDestroy()
        {
            if (allSlots.Contains(this))
            {
                allSlots.Remove(this);
            }
        }

        void Start()
        {
            farmManager = FindFirstObjectByType<FarmManager>();

            activateButton = UIManager.instance.farmActivateButton;
            releaseButton = UIManager.instance.farmReleaseButton;

            activateButton.onClick.RemoveAllListeners(); // 기존 리스너 제거
            releaseButton.onClick.RemoveAllListeners();

            activateButton.onClick.AddListener(ConfirmWalk);
            releaseButton.onClick.AddListener(ConfirmRelease);

            if (!allSlots.Contains(this))
            {
                allSlots.Add(this);
            }

            ActiveSkill activeSkill = FindFirstObjectByType<ActiveSkill>();
            if(activeSkill != null)
            {
                SkillType skillType = activeSkill.skillType; // 컴포넌트의 enum 값 가져오기
            }

            UpdateUI();
        }

        public void SetFriend(FarmData friend)
        {
            // 변경 사항이 있을 때만 처리
            if (currentFriend == friend) return;

            // 기존 친구 제거
            if (currentFriend != null)
            {
                farmManager.ReapplyAllPassiveSkills();
            }

            currentFriend = friend;
            UpdateUI();

            // 새 친구 추가
            if (currentFriend != null)
            {
                farmManager.ReapplyAllPassiveSkills();
            }
        }

        public void ClearSlot()
        {
            if (currentFriend == null) return;

            FarmData friendToRemove = currentFriend;
            currentFriend = null;
            
            // 패시브 스킬 재적용
            farmManager.ReapplyAllPassiveSkills();

            // UI 완전 초기화 (잔상 방지)
            friendIconImage.sprite = null;
            friendIconImage.gameObject.SetActive(false);
            buffIconImage.sprite = null;
            buffIconImage.gameObject.SetActive(false);
            friendNameText.text = "";

            // UI 강제 갱신
            UpdateUI();
        }

        public bool IsEmpty()
        {
            return currentFriend == null;
        }

        public bool ContainsFriend(FarmData friend)
        {
            return currentFriend == friend;
        }

        // 슬롯을 클릭하면 UI 패널 표시
        public void OnSlotClicked()
        {
            if (currentFriend == null) return;

            selectedSlot = this; // 클릭한 슬롯 저장
            ShowChoicePanel();
        }



        public void ShowChoicePanel()
        {
            UIManager.instance.farmChoicePanel.SetActive(true);
            UIManager.instance.farmChoiceText.text = $"{currentFriend.friendName}을(를)\n어떻게 하시겠습니까?";

            SetButton(activateButton, "같이 걷기", ConfirmWalk);
            SetButton(releaseButton, "풀어주기", ConfirmRelease);
        }

        private void ConfirmWalk()
        {
            UIManager.instance.farmChoiceText.text = $"{currentFriend.friendName}과(와)\n같이 걸으시겠습니까?\n(기존 친구는 농장으로 이동합니다.)";

            SetButton(activateButton, "예", OnActivateFriend);
            SetButton(releaseButton, "아니요", ClosePanel);
        }

        private void ConfirmRelease()
        {
            UIManager.instance.farmChoiceText.text = $"{currentFriend.friendName}을(를) 정말로 농장에서\n풀어주시겠습니까?\n(풀어준 친구는 농장에서 사라집니다.)";

            SetButton(activateButton, "예", OnReleaseFriend);
            SetButton(releaseButton, "아니요", ClosePanel);
        }

        private void ClosePanel()
        {
            UIManager.instance.farmChoicePanel.SetActive(false);
        }

        private void SetButton(Button button, string text, UnityEngine.Events.UnityAction action)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
            TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();
            if (buttonText != null)
            {
                buttonText.text = text;
            }
        }



        // 친구 활성화 버튼
        private void OnActivateFriend()
        {
            if (selectedSlot == null || selectedSlot.currentFriend == null) return;

            ActiveSkill activeSkill = FindFirstObjectByType<ActiveSkill>();

            // 기존에 활성화된 친구가 있으면 먼저 비활성화
            if (farmManager.CurrentlyActiveFriend != null)
            {
                activeSkill?.SetFriendActive(false, farmManager.CurrentlyActiveFriend);
            }

            // 새 친구 활성화
            farmManager.CurrentlyActiveFriend = selectedSlot.currentFriend;

            // 모든 슬롯 색상 초기화
            foreach (var slot in allSlots)
            {
                if (slot.slotBackground != null)
                    slot.slotBackground.color = new Color(0.4f, 0.4f, 0.4f);
            }

            // 새 친구 활성화
            selectedSlot.slotBackground.color = new Color(0.43f, 0.8f, 0.2f);
            farmManager.CurrentlyActiveFriend = selectedSlot.currentFriend;

            // 액티브 스킬 설정 및 패시브 스킬 해제
            if (activeSkill != null)
            {
                activeSkill.skillType = selectedSlot.currentFriend.skillType;
                activeSkill.SetPassiveSkill(PassiveSkillType.None); // 활성화된 친구는 패시브 스킬 해제
                activeSkill.SetFriendActive(true, selectedSlot.currentFriend);
            }

            UIManager.instance.farmChoicePanel.SetActive(false);

            // 친구 모델 활성화 업데이트
            farmManager.UpdateActiveModel();
        }

        // 친구 풀어주기 버튼
        private void OnReleaseFriend()
        {
            if (selectedSlot == null || selectedSlot.currentFriend == null) return;

            ActiveSkill activeSkill = FindFirstObjectByType<ActiveSkill>();
            FarmData releasedFriend = selectedSlot.currentFriend;
            

            // 활성화된 친구인 경우 처리
            if (farmManager.CurrentlyActiveFriend == releasedFriend)
            {
                // 액티브 스킬 해제
                if (activeSkill != null)
                {
                    activeSkill.DeactivateSkill();
                    activeSkill.skillType = SkillType.None; // 스킬 타입도 None으로 초기화
                }
                farmManager.CurrentlyActiveFriend = null;
            }

            // 패시브 스킬 제거 (모든 경우)
            activeSkill?.RemovePassiveSkill(releasedFriend);

            farmManager.RemoveFriend(releasedFriend);
            selectedSlot.ClearSlot();

            // 선택된 슬롯을 백업
            FarmSlot slotToClear = selectedSlot;

            // 친구 데이터 삭제
            farmManager.RemoveFriend(slotToClear.currentFriend);

            // 슬롯 초기화
            slotToClear.ClearSlot();
            slotToClear.UpdateUI(); // UI 강제 갱신

            // 활성화 색상 초기화
            if (slotToClear.slotBackground != null)
            {
                slotToClear.slotBackground.color = new Color(0.4f, 0.4f, 0.4f); // #666666
            }

            // 선택된 슬롯 초기화
            selectedSlot = null;
            
            UIManager.instance.farmChoicePanel.SetActive(false);
            UpdateUI();

            // 남은 친구들의 패시브 스킬 재적용
            ReapplyAllPassiveSkills();

            // 친구 모델 활성화 업데이트
            farmManager.UpdateActiveModel();
        }

        // 모든 패시브 스킬 재적용 (친구가 제거된 후 호출)
        private void ReapplyAllPassiveSkills()
        {
            ActiveSkill activeSkill = FindFirstObjectByType<ActiveSkill>();
            if (activeSkill == null) return;

            // 기존 패시브 스킬 초기화
            activeSkill.SetPassiveSkill(PassiveSkillType.None);

            // 농장에 있는 모든 친구들의 패시브 스킬 적용
            foreach (var slot in allSlots)
            {
                if (slot.currentFriend != null && slot.currentFriend != farmManager.CurrentlyActiveFriend && 
                    slot.currentFriend.passiveSkillType != PassiveSkillType.None)
                {
                    activeSkill.SetPassiveSkill(slot.currentFriend.passiveSkillType);
                }
            }
        }

        // 슬롯이 채워져 있는지 여부 체크
        public bool IsOccupied()
        {
            return currentFriend != null;
        }

        public void UpdateUI()
        {
            if (currentFriend != null)
            {
                friendIconImage.gameObject.SetActive(true);
                friendIconImage.sprite = currentFriend.friendIcon;
                friendNameText.text = currentFriend.friendName;
                buffIconImage.gameObject.SetActive(true);
                buffIconImage.sprite = currentFriend.buffIcon;
            }
            else
            {
                friendIconImage.gameObject.SetActive(false);
                buffIconImage.gameObject.SetActive(false);
                friendNameText.text = "";
            }
        }
    }
}