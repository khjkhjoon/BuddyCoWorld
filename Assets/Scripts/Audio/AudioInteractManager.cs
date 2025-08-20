using UnityEngine;

namespace Buddyco
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioInteractManager : MonoBehaviour
    {
        [SerializeField] private AudioClip[] interactClips;
        private AudioSource audioSource;
        private AudioClip interactClip;

        void Start()
        {
            audioSource = this.GetComponent<AudioSource>();
        }

        public void PlayClip(string interact)
        {
            BGMPlayClip(interact);
            audioSource.clip = interactClip;
            audioSource.Play();
        }
        public void StopClip() { audioSource.Stop(); }

        AudioClip BGMPlayClip(string interact)
        {
            switch (interact)
            {
                case "낚시": interactClip = interactClips[0]; break;
                case "채집": interactClip = interactClips[1]; break;
            }
            return interactClip;
        }
    }
}