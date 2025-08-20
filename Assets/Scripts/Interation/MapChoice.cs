using UnityEngine;

namespace Buddyco
{
    public class MapChoice : MonoBehaviour, IInteractable
    {
        [SerializeField] private Transform playerTransform;

        public void Interact()
        {
            // 맵 선택 창 활성화
            UIManager.instance.MapChoiceActivate();
        }

        public void GoingParadise()
        {
            MapManager.instance.GoingParadise();
        }

        public void GoingSnow()
        {
            MapManager.instance.GoingSnow();
        }

        public void GoingDesert()
        {
            MapManager.instance.GoingDesert();
        }

        public void GoingRock()
        {
            MapManager.instance.GoingRock();
        }
    }
}