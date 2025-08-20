using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Buddyco
{
    public class LoadingAudioPlayer : MonoBehaviour
    {
        public RandomAudioPlayer loadingAudio;

        // Start is called before the first frame update
        void Start()
        {
            loadingAudio?.PlayRandomClip();
        }
    }
}