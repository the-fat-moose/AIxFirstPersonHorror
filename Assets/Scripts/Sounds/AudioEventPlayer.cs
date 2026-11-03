
using UnityEngine;

namespace Moose
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioEventPlayer : MonoBehaviour
    {
        [Header("Audio Clips")]
        [SerializeField] private AudioClip[] audioClips;

        [Header("Settings")]
        [SerializeField, Range(0f, 1f)]
        private float volume = 1f;

        [SerializeField] private bool randomizePitch = false;

        [SerializeField] private Vector2 pitchRange =
            new Vector2(0.9f, 1.1f);

        private AudioSource audioSource;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
        }

        // Plays a random clip from the assigned list.
        public void PlayRandom()
        {
            if (audioClips == null || audioClips.Length == 0)
                return;

            int index = Random.Range(0, audioClips.Length);

            PlayClip(index);
        }

        // Plays a specific clip by its index.
        public void PlayClip(int index)
        {
            if (audioClips == null ||
                index < 0 ||
                index >= audioClips.Length)
                return;

            AudioClip clip = audioClips[index];

            if (clip == null)
                return;

            audioSource.pitch = randomizePitch
                ? Random.Range(pitchRange.x, pitchRange.y)
                : 1f;

            audioSource.PlayOneShot(clip, volume);
        }

        // Called by Robot Kyle's animation events.
        public void OnFootstep()
        {
            PlayRandom();
        }
    }
}