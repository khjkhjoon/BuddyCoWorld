using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Buddyco
{
    public class CutSceneManager : MonoBehaviour
    {
        public static CutSceneManager instance;

        [Header("Timeline")]
        public PlayableDirector playableDirector;
        public TimelineAsset[] timelineAssets;

        [Header("Movement Settings")]
        public float moveSpeed = 2f;
        public float rotateSpeed = 90f;

        [Header("Cutscene Settings")]
        public Transform playerCutscenePosition;

        private void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;

            if (playableDirector != null)
                playableDirector.stopped += OnCutsceneEnd;
        }

        private void OnCutsceneEnd(PlayableDirector director)
        {
            UIManager.instance.UIActivate();
            if (PlayerController.instance != null)
                PlayerController.instance.SetInputBlock(false);

            if (!GameManager.instance.hasPlayedMainQuest)
            {
                GameManager.instance.hasPlayedMainQuest = true;
                GameManager.instance.ShowCursorFunction();
                UIManager.instance.mainQuestMessage.SetActive(true);
                QuestManager.Instance.StartQuest("QuestMain");
            }

            if (GameManager.instance.hasPlayedMainQuest && GameManager.instance.hasPlayedBossKill && !GameManager.instance.hasPlayedLoadHome)
            {
                QuestManager.Instance.CompleteQuest("QuestMain");
                MapManager.instance.GoingParadise();
                GameManager.instance.hasPlayedLoadHome = true;
            }

            if (GameManager.instance.hasPlayedEnding && GameManager.instance.state == GameManager.State.ENDING)
            {
                GameManager.instance.state = GameManager.State.PLAYING;
            }
        }

        public void TryPlayCutscene(Collider trigger)
        {
            if (trigger.CompareTag("OpeningCutScene") && !GameManager.instance.hasPlayedOpening)
            {
                GameManager.instance.hasPlayedOpening = true;
                StartCutscene(0, PlayOpeningCutscene());
            }

            if (trigger.CompareTag("EndingCutScene") && !GameManager.instance.hasPlayedEnding && GameManager.instance.hasPlayedBossKill)
            {
                GameManager.instance.hasPlayedEnding = true;
                StartCutscene(2, PlayEndingCutscene());
            }
        }

        private void StartCutscene(int timelineIndex, IEnumerator routine)
        {
            playableDirector.Play(timelineAssets[timelineIndex]);

            UIManager.instance.UIDeActivate();

            if (PlayerController.instance != null)
                PlayerController.instance.SetInputBlock(true);

            StartCoroutine(routine);
        }

        private IEnumerator PlayOpeningCutscene()
        {
            yield return MoveForward(1.8f);
            yield return Rotate(Vector3.up, -90f);
            yield return MoveForward(1.1f);
            yield return Rotate(Vector3.up, -90f);
        }

        public IEnumerator PlayBossKillCutscene()
        {
            GameManager.instance.state = GameManager.State.ENDING;

            if (playerCutscenePosition != null)
                PlayerController.instance.transform.position = playerCutscenePosition.position;

            yield return new WaitForSeconds(5f);
            yield return EndingAnimation(10f);
        }

        private IEnumerator PlayEndingCutscene()
        {
            yield return MoveForward(2.2f);
            yield return Rotate(Vector3.up, -90f);
            yield return MoveForward(3.7f);
            yield return InteractionAnimation(5f);
            yield return EndingAnimation(5f);
        }

        private IEnumerator MoveForward(float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                Vector3 move = PlayerController.instance.transform.forward * moveSpeed;
                PlayerController.instance.GetComponent<CharacterController>().Move(move * Time.deltaTime);
                PlayerController.instance.SetMoveForward();
                elapsed += Time.deltaTime;
                yield return null;
            }
        }

        private IEnumerator Rotate(Vector3 axis, float angle)
        {
            float rotated = 0f;
            float sign = Mathf.Sign(angle);
            float target = Mathf.Abs(angle);
            while (rotated < target)
            {
                float step = rotateSpeed * Time.deltaTime;
                PlayerController.instance.transform.Rotate(axis, step * sign);
                rotated += step;
                yield return null;
            }
        }

        private IEnumerator InteractionAnimation(float duration)
        {
            Coroutine anim = StartCoroutine(PlayerController.instance.InteractionAnimation(duration));
            yield return new WaitForSeconds(duration);
            yield return anim;
        }

        private IEnumerator EndingAnimation(float duration)
        {
            Coroutine anim = StartCoroutine(PlayerController.instance.EndingAnimation(duration));
            yield return new WaitForSeconds(duration);
            yield return anim;
        }
    }
}