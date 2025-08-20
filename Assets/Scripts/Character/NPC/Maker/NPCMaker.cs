using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Buddyco
{
    public class NPCMaker : MonoBehaviour
    {
        public UnitData npcData;
        private NPCController npcController;
        private NPCManagerName nameManager;
        private NPCManagerKindChild kindChildManager;
        private NPCManagerPersona personaManager;

        void Update()
        {
            nameManager = GetComponent<NPCManagerName>();
            kindChildManager = GetComponent<NPCManagerKindChild>();
            personaManager = GetComponent<NPCManagerPersona>();

            string currentSceneName = MapManager.instance.currentIsland.ToString();

            Dictionary<string, string[]> npcTypes = new Dictionary<string, string[]>()
            {
                { "Paradise", new string[] { "개", "닭", "사슴" } },
                { "Snow", new string[] { "고양이", "펭귄" } },
                { "Desert", new string[] { "호랑이", "말" } }
            };

            if (npcTypes.ContainsKey(currentSceneName))
            {
                StartCoroutine(CreateNPCsWithDelay(npcTypes[currentSceneName]));
            }
        }

        IEnumerator CreateNPCsWithDelay(string[] npcTypes)
        {
            foreach (string npcType in npcTypes)
            {
                while (NPCObjectNotEnough(KindTranslation(npcType)))
                {
                    NPCMaking(npcType);
                    yield return new WaitForSeconds(10f); // 10초 대기
                }
            }
        }

        private void NPCMaking(string unitKind)
        {
            npcData = ScriptableObject.CreateInstance<UnitData>();

            // 이름 랜덤으로 설정
            npcData.unitName = nameManager.GetRandomName();

            // 성향 랜덤으로 설정
            npcData.unitPropensity = UnityEngine.Random.Range(0, 2) == 0 ? -1 : 1;

            // 성향 하위 성격 설정
            personaManager.SetBasedOnPropensity(npcData.unitPropensity, ref npcData.unitPersona);

            // 종족 설정
            npcData.unitKind = unitKind;

            // 종족 하위 설정
            kindChildManager.SetBasedOnKind
            (
                npcData.unitKind,
                ref npcData.unitModel,
                ref npcData.unitImage,
                ref npcData.unitLocation,
                ref npcData.unitCoordinate,
                ref npcData.moveSpeed,
                ref npcData.maxHealth,
                ref npcData.Damage,
                ref npcData.attackCooltime
            );

            // 파일 저장 경로 설정
            string path = $"Assets/Resources/UnitData/NPC/{KindTranslation(unitKind)}Data";
            string filePath = path + ".asset";
            int count = 1;
            while (AssetDatabase.LoadAssetAtPath<UnitData>(filePath) != null)
            {
                // 파일명이 이미 존재하면 카운트를 증가시킨 후 새로운 파일명 생성
                filePath = path + count.ToString() + ".asset";
                count++;
            }

            // 유니티 에셋으로 파일 저장
            AssetDatabase.CreateAsset(npcData, filePath);
            AssetDatabase.SaveAssets();

            // npcData.unitModel을 씬에 배치
            if (npcData.unitModel != null && npcData.unitCoordinate != null)
            {
                GameObject npcInstance = Instantiate(npcData.unitModel, npcData.unitCoordinate.position, npcData.unitCoordinate.rotation);
                npcInstance.name = KindTranslation(npcData.unitKind);

                // npcInstance의 npcController 컴포넌트를 가져와서 npcData의 정보를 초기화
                npcController = npcInstance.GetComponent<NPCController>();
                if (npcController != null)
                {
                    // npcData 정보를 npcController에 연결
                    npcController.npcUnitData = npcData;


                    // MeleeAttack 연결
                    var meleeAttack = npcInstance.GetComponentInChildren<MeleeAttack>();
                    if (meleeAttack != null)
                    {
                        meleeAttack.SetOwner(npcInstance);
                    }
                    else
                    {
                        Debug.LogWarning("MeleeAttack component is missing on NPC!");
                    }

                    // 색상 랜덤으로 설정
                    ActivateRandomModel(npcController);
                }
                else
                {
                    Debug.LogWarning("NPC instance is missing the npcController.");
                }
            }
            else
            {
                Debug.LogWarning("NPC model or coordinate is missing!");
            }
        }

        private bool NPCObjectNotEnough(string objectName)
        {
            if (ObjectCount(objectName) < 2) { return true; } else { return false; };
        }

        private int ObjectCount(string objectName)
        {
            int count = 0;

            GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);

            foreach (GameObject obj in allObjects)
            {
                if (obj.activeInHierarchy && obj.name.Contains(objectName))
                {
                    count++;
                }
            }

            return count;
        }

        private string KindTranslation(string unitKind) // 번역
        {
            switch (unitKind)
            {
                case "호랑이": unitKind = "Tigers"; break;
                case "말": unitKind = "Horses"; break;
                case "개": unitKind = "Dogs"; break;
                case "고양이": unitKind = "Kittys"; break;
                case "펭귄": unitKind = "Penguins"; break;
                case "사슴": unitKind = "Deers"; break;
                case "닭": unitKind = "Chickens"; break;
            }

            return unitKind;
        }

        void ActivateRandomModel(NPCController npc)
        {
            if (npc.npcColors.Count == 0) return;

            // 현재 활성화된 모델의 Emission 상태 저장
            SkinnedMeshRenderer currentRenderer = npc.skinnedMeshRenderer;
            Color currentEmission = Color.black;
            if (currentRenderer != null && currentRenderer.material.HasProperty("_EmissionColor"))
            {
                currentEmission = currentRenderer.material.GetColor("_EmissionColor");
            }

            // 모든 색상 모델 비활성화
            foreach (var colorModel in npc.npcColors)
            {
                colorModel.SetActive(false);
            }

            // 랜덤 모델 선택 및 활성화
            int randomIndex = UnityEngine.Random.Range(0, npc.npcColors.Count);
            GameObject activeModel = npc.npcColors[randomIndex];
            activeModel.SetActive(true);

            SkinnedMeshRenderer newRenderer = activeModel.GetComponentInChildren<SkinnedMeshRenderer>();
            if (newRenderer == null) return;

            // 머티리얼 복제 및 Emission 설정 복원
            Material[] newMaterials = new Material[newRenderer.sharedMaterials.Length];
            for (int i = 0; i < newMaterials.Length; i++)
            {
                newMaterials[i] = new Material(newRenderer.sharedMaterials[i]);
                
                if (newMaterials[i].HasProperty("_EmissionColor"))
                {
                    newMaterials[i].EnableKeyword("_EMISSION");
                    newMaterials[i].SetColor("_EmissionColor", currentEmission);
                    newMaterials[i].globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                }
            }
            newRenderer.materials = newMaterials;

            // NPCController에 새로운 렌더러 업데이트
            npc.UpdateSkinnedMeshRenderer(newRenderer);

            var damageable = npc.GetComponent<Damageable>();
            if (damageable != null)
            {
                damageable.RefreshRenderers();
            }


            // 현재 애니메이터 상태 저장
            var currentAnimator = npc.Animator;

            // 새로운 모델의 애니메이터 설정
            Animator newModelAnimator = activeModel.GetComponent<Animator>();
            if (newModelAnimator == null)
            {
                newModelAnimator = activeModel.AddComponent<Animator>();
                newModelAnimator.runtimeAnimatorController = currentAnimator.runtimeAnimatorController;
                newModelAnimator.avatar = currentAnimator.avatar;
            }
            
            // 애니메이션 상태 복원
            npc.UpdateAnimator(newModelAnimator); // 새로운 메서드 추가 필요
        }
    }
}