using UnityEngine;

namespace Buddyco
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioBGMManager : MonoBehaviour
    {
        [SerializeField] private AudioClip[] BGMClips;
        private AudioSource audioSource;
        private AudioClip BGMClip;

        private MapManager mapManager;
        private MapManager.MapType currentIsland;
        private MapManager.MapType lastIsland;

        private GameManager.State currentState;
        private GameManager.State lastState;

        void Start()
        {
            audioSource = GetComponent<AudioSource>();
            mapManager = GetComponent<MapManager>();

            currentIsland = mapManager.currentIsland;
            lastIsland = currentIsland;

            currentState = GameManager.instance.state;
            lastState = currentState;

            PlayClip(currentState);
        }

        void Update()
        {
            currentIsland = mapManager.currentIsland;
            currentState = GameManager.instance.state;

            // 퍼즈 상태인 경우
            if (currentState == GameManager.State.PAUSE)
            {
                if (audioSource.isPlaying)
                    audioSource.Pause();
            }
            else
            {
                // 퍼즈가 해제되었을 때
                if (!audioSource.isPlaying && audioSource.clip != null)
                {
                    audioSource.Play(); // UnPause 대신 Play로 확실하게 재생
                }

                // 퍼즈 상태가 아니라면 상태 변화 확인
                if (currentState != lastState || currentIsland != lastIsland)
                {
                    PlayClip(currentState);
                    lastIsland = currentIsland;
                    lastState = currentState;
                }
            }
        }

        private void PlayClip(GameManager.State state)
        {
            AudioClip newClip = null;

            switch (state)
            {
                case GameManager.State.MAINMENU:
                    newClip = BGMClips[0];
                    break;
                case GameManager.State.PLAYING:
                    newClip = BGMPlayClip(currentIsland);
                    break;
                case GameManager.State.DIE:
                    newClip = BGMClips[5];
                    break;
                case GameManager.State.ENDING:
                    newClip = BGMClips[6];
                    break;
            }

            if (newClip != null && audioSource.clip != newClip)
            {
                audioSource.clip = newClip;
                audioSource.Play();
            }
        }

        AudioClip BGMPlayClip(MapManager.MapType island)
        {
            switch (island)
            {
                case MapManager.MapType.Paradise: return BGMClips[1];
                case MapManager.MapType.Snow: return BGMClips[2];
                case MapManager.MapType.Desert: return BGMClips[3];
                case MapManager.MapType.Rock: return BGMClips[4];
                default: return null;
            }
        }
    }
}