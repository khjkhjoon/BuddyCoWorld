using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingText : MonoBehaviour
{
    [SerializeField] private TMP_Text loadingText;

    private float timer = 0f;
    private string[] loadingPhases = { "Loading.", "Loading..", "Loading..." };
    private int index = 0;


    // 로딩 팁 텍스트 목록
    private string[] loadingTips =
    {
        "Tip. 나무에 F를 눌러 채집을 해보세요! 맛있는 사과를 얻을 수 있습니다!",
        "Tip. 식물에 F를 눌러 채집을 해보세요! 건강에 좋은 토마토를 얻을 수 있습니다!",
        "Tip. 강가에서 F를 눌러 낚시를 해보세요! 배고플 땐 생선이 최고죠!",
        "Tip. 고기를 얻어야 한다구요? 전투를 시작 해봅시다!",
        "Tip. 친절한 친구들에게 F를 눌러 대화를 걸어보세요!",
        "Tip. 조작법을 잊으셨다면, O를 눌러 언제든 확인할 수 있습니다!",
        "Tip. 동물 친구들은 패시브와 액티브 스킬을 가지고 있습니다.",
        "Tip. 함께 하는 친구의 액티브 스킬만 사용 가능합니다.",
        "Tip. 농장에 있는 친구들은 패시브 스킬만 적용됩니다."
    };

    [SerializeField] private TMP_Text TipText;

    void Start()
    {
        ShowRandomTip();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 0.5f)
        {
            loadingText.text = loadingPhases[index];
            index = (index + 1) % loadingPhases.Length;
            timer = 0f;
        }
    }

    // 랜덤한 로딩 팁을 표시하는 함수
    public void ShowRandomTip()
    {
        int randomIndex = Random.Range(0, loadingTips.Length); // 랜덤 인덱스 생성
        TipText.text = loadingTips[randomIndex];  // 해당 인덱스의 텍스트 표시
    }
}