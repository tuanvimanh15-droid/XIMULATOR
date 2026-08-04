using UnityEngine;

namespace XIMULATOR.Prototype
{
    /// <summary>
    /// Creates lightweight procedural audio cues for core game events.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class PrototypeAudioManager : MonoBehaviour
    {
        private AudioSource audioSource;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        public void PlayPickup() => PlayTone(880f, 0.12f);
        public void PlayStart() => PlayTone(523.25f, 0.2f);
        public void PlayGameOver() => PlayTone(220f, 0.45f);

        private void PlayTone(float frequency, float duration)
        {
            audioSource.Stop();
            audioSource.clip = CreateClip(frequency, duration);
            audioSource.Play();
        }

        private AudioClip CreateClip(float frequency, float duration)
        {
            const int sampleRate = 44100;
            int sampleCount = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * 0.2f;
            }

            AudioClip clip = AudioClip.Create($"Tone_{frequency}", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
