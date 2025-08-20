using Buddyco;
using UnityEngine;

public class MinimapChange : MonoBehaviour
{
    [SerializeField] private Material red;
    [SerializeField] private Material blue;
    [SerializeField] private Renderer miniMap;

    private NPCController npcController;
    private UnitData npc;
    private GameObject player;
    private PlayerController playerController;

    private void Start()
    {
        npcController = this.GetComponent<NPCController>();
        npc = npcController.npcUnitData;
        player = GameObject.FindWithTag("Player");
        playerController = player.GetComponent<PlayerController>();
    }

    private void Update()
    {
        if (npc.unitPropensity > 0)
        {
            if (playerController.isGood) { ChangeMapColor(2, miniMap); }
            else { ChangeMapColor(1, miniMap); }
        }
        else if (npc.unitPropensity < 0)
        {
            if (playerController.isGood) { ChangeMapColor(1, miniMap); }
            else { ChangeMapColor(2, miniMap); }
        }
    }

    private void ChangeMapColor(int colorNum, Renderer renderer)
    {
        if (renderer != null && red != null && blue != null)
        {
            switch (colorNum)
            {
                case 1: renderer.material = red; break;
                case 2: renderer.material = blue; break;
            }
        }
    }
}
