using Buddyco;
using UnityEngine;

public class MenuSystemAudioManager : MonoBehaviour
{
    private void OnEnable()
    {
        // 같은 GameObject에 붙어 있는 OtherComponent 가져오기
        RandomAudioPlayer other = GetComponent<RandomAudioPlayer>();

        // null 체크 후 함수 호출
        if (other != null)
        {
            other.PlayRandomClip();
        }
        else
        {
            Debug.LogWarning("RandomAudioPlayer를 찾을 수 없습니다.");
        }
    }
}
