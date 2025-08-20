using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine;

namespace Buddyco
{
    public class AudioSFXManager : MonoBehaviour
    {
        public AudioMixer audioMixer;
        public Slider audioSlider;

        private void Start()
        {
            audioSlider = GetComponent<Slider>();
        }

        public void SFXAudioControl()
        {
            float sound = audioSlider.value;
            if (Mathf.Approximately(sound, -40f))
                audioMixer.SetFloat("SFX", -80);
            else audioMixer.SetFloat("SFX", sound);
        }
    }
}