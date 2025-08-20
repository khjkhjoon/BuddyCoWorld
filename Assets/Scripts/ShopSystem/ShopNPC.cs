using UnityEngine;

namespace Buddyco
{
    public class ShopNPC : MonoBehaviour, IInteractable
    {
        private string npcName = "고블린 상인";
        public string[] greetings = {
            "다른 곳에서는 구할 수 없는 물건이지... 얼른 골라보라구, 서두르지 않으면 기회를 놓칠 거다.",
            "이 물건들.. 하자가 있군. 그러니 가격은 좀 깎일거야!"
        };
        public RandomAudioPlayer talkPlayer;

        public void Interact()
        {
            string greeting = greetings[0];
            ShopUIManager.instance.OpenShop(npcName, greeting);
            TalkPlayAudio();
            GameManager.instance.ShowCursorFunction();
        }

        public string GetNPCName()
        {
            return npcName;
        }

        private void TalkPlayAudio()
        {
            talkPlayer?.PlayRandomClip();
        }
    }
}