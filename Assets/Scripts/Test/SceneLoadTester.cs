using UnityEngine;

namespace Buddyco
{
    public class SceneLoadTester : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                MapManager.instance.GoingParadise();
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                MapManager.instance.GoingSnow();
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                MapManager.instance.GoingDesert();
            }

            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                MapManager.instance.GoingRock();
            }
        }
    }
}