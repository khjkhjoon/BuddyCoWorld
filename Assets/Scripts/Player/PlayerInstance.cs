using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    public class PlayerInstance : MonoBehaviour
    {
        public static PlayerInstance instance;
        private PlayerController playerController;
        
        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void InitializePlayerManually(int sceneIndex)
        {
            StartCoroutine(InitializePlayer(sceneIndex));
        }

        private IEnumerator InitializePlayer(int sceneIndex)
        {
            yield return null;

            Vector3 spawnPosition = GetSceneStartPosition(sceneIndex);
            transform.position = spawnPosition;

            playerController = GetComponentInChildren<PlayerController>(true);
            if (playerController == null) yield break;

            if (playerController.transform.parent != transform)
            {
                playerController.transform.SetParent(transform, false);
            }

            playerController.transform.localPosition = Vector3.zero;

            CharacterController cc = playerController.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
            }
            playerController.transform.position = spawnPosition;
            if (cc != null)
            {
                cc.enabled = true;
            }
        }

        public void SetPlayerPosition(int sceneIndex)
        {
            if (playerController == null) return;
            InitializePlayerManually(sceneIndex);
            Vector3 position = GetSceneStartPosition(sceneIndex);
            playerController.transform.position = position;
        }

        private Vector3 GetSceneStartPosition(int sceneIndex)
        {
            return sceneIndex switch
            {
                0 => new Vector3(-42f, 8f, 34f),     // 푸른낙원 섬
                1 => new Vector3(-42f, 8f, 34f),     // 눈꽃 섬
                2 => new Vector3(-42f, 8f, 34f),     // 황금모래 섬
                3 => new Vector3(-42f, 8f, 34f),     // 붉은바위 섬
                _ => new Vector3(-42f, 8f, 34f)
            };
        }

        public void RegisterPlayerController(PlayerController controller)
        {
            playerController = controller;
        }
    }
}