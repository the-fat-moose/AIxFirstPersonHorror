using UnityEngine;

namespace Moose
{
    [RequireComponent(typeof(AudioEventPlayer))]
    public class WardenAudio : MonoBehaviour
    {
        private AudioEventPlayer audioPlayer;

        private void Awake()
        {
            audioPlayer = GetComponent<AudioEventPlayer>();
        }

        // Called by Robot Kyle's animation events.
        public void OnFootstep()
        {
            audioPlayer.PlayRandom();
        }
    }
}