using UnityEngine;
using System.Collections.Generic;

namespace Buddyco
{
    public class NPCManagerKindChild : MonoBehaviour
    {
        [SerializeField] private List<GameObject> npcModels = new List<GameObject>();
        [SerializeField] private List<Sprite> npcSprites = new List<Sprite>();
        [SerializeField] private List<Transform> npcParadiseCoordinate = new List<Transform>();
        [SerializeField] private List<Transform> npcSnowCoordinate = new List<Transform>();
        [SerializeField] private List<Transform> npcDesertCoordinate = new List<Transform>();

        private System.Random random = new System.Random();
        private HashSet<Transform> usedCoordinates = new HashSet<Transform>();

        public Transform GetRandomCoordinate(List<Transform> Coordinate)
        {
            if (usedCoordinates.Count == Coordinate.Count)
            {
                // 모든 좌표가 사용되었으면 초기화
                usedCoordinates.Clear();
            }

            // 중복되지 않는 좌표를 찾을 때까지 반복
            Transform selectedCoordinate = null;
            do
            {
                int index = random.Next(Coordinate.Count);
                selectedCoordinate = Coordinate[index];
            }
            while (usedCoordinates.Contains(selectedCoordinate));

            // 선택된 좌표를 사용된 좌표 목록에 추가
            usedCoordinates.Add(selectedCoordinate);

            return selectedCoordinate;
        }

        public void SetBasedOnKind
        (
            string npcKind,
            ref GameObject npcModel,
            ref Sprite npcImage,
            ref string npcLocation,
            ref Transform unitCoordinate,
            ref float npcMoveSpeed,
            ref int npcMaxHealth,
            ref int npcDamage,
            ref float npcAttackCooltime
        )
        {
            switch (npcKind)
            {
                case "닭":
                    npcModel = npcModels[0];
                    npcImage = npcSprites[0];
                    npcLocation = "푸른낙원섬";
                    unitCoordinate = GetRandomCoordinate(npcParadiseCoordinate);
                    npcMoveSpeed = 4;
                    npcMaxHealth = 10;
                    npcDamage = 1;
                    npcAttackCooltime = 1;
                    break;
                case "사슴":
                    npcModel = npcModels[1];
                    npcImage = npcSprites[1];
                    npcLocation = "푸른낙원섬";
                    unitCoordinate = GetRandomCoordinate(npcParadiseCoordinate);
                    npcMoveSpeed = 2;
                    npcMaxHealth = 30;
                    npcDamage = 2;
                    npcAttackCooltime = 1;
                    break;
                case "개":
                    npcModel = npcModels[2];
                    npcImage = npcSprites[2];
                    npcLocation = "푸른낙원섬";
                    unitCoordinate = GetRandomCoordinate(npcParadiseCoordinate);
                    npcMoveSpeed = 2;
                    npcMaxHealth = 20;
                    npcDamage = 2;
                    npcAttackCooltime = 1;
                    break;
                case "말":
                    npcModel = npcModels[3];
                    npcImage = npcSprites[3];
                    npcLocation = "황금모래섬";
                    unitCoordinate = GetRandomCoordinate(npcDesertCoordinate);
                    npcMoveSpeed = 1;
                    npcMaxHealth = 40;
                    npcDamage = 2;
                    npcAttackCooltime = 1;
                    break;
                case "고양이":
                    npcModel = npcModels[4];
                    npcImage = npcSprites[4];
                    npcLocation = "눈꽃섬";
                    unitCoordinate = GetRandomCoordinate(npcSnowCoordinate);
                    npcMoveSpeed = 3;
                    npcMaxHealth = 15;
                    npcDamage = 1;
                    npcAttackCooltime = 1;
                    break;
                case "펭귄":
                    npcModel = npcModels[5];
                    npcImage = npcSprites[5];
                    npcLocation = "눈꽃섬";
                    unitCoordinate = GetRandomCoordinate(npcSnowCoordinate);
                    npcMoveSpeed = 1;
                    npcMaxHealth = 50;
                    npcDamage = 3;
                    npcAttackCooltime = 1;
                    break;
                case "호랑이":
                    npcModel = npcModels[6];
                    npcImage = npcSprites[6];
                    npcLocation = "황금모래섬";
                    unitCoordinate = GetRandomCoordinate(npcDesertCoordinate);
                    npcMoveSpeed = 3;
                    npcMaxHealth = 40;
                    npcDamage = 4;
                    npcAttackCooltime = 1;
                    break;
            }
        }
    }
}