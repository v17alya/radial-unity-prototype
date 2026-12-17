using UnityEngine;

namespace RadialPrototype.Game.Audio
{
    /// <summary>
    /// Plays the game's sounds through its own audio sources: one for the music, one for the vortex loop, and a
    /// small ring of sources for one-shots, so a pitch change never touches a sound that is still ringing.
    /// </summary>
    [AddComponentMenu(GameMenus.Root + "Audio View")]
    public sealed class AudioView : MonoBehaviour, IAudioOutput
    {
        [SerializeField]
        private AudioSource _music = null!;

        [SerializeField]
        private AudioSource _vortex = null!;

        [SerializeField]
        private AudioSource[] _oneShots = new AudioSource[0];

        private int _next;

        public void PlayOnce(AudioClip clip, float volume, float pitch)
        {
            if (_oneShots.Length == 0)
            {
                return;
            }

            AudioSource source = _oneShots[_next];
            _next = (_next + 1) % _oneShots.Length;
            source.pitch = pitch;
            source.PlayOneShot(clip, volume);
        }

        public void Loop(AudioChannel channel, AudioClip clip)
        {
            AudioSource source = Source(channel);
            if (source.isPlaying && source.clip == clip)
            {
                return;
            }

            source.clip = clip;
            source.loop = true;
            source.Play();
        }

        public void SetVolume(AudioChannel channel, float volume)
        {
            Source(channel).volume = volume;
        }

        private AudioSource Source(AudioChannel channel)
        {
            return channel == AudioChannel.Music ? _music : _vortex;
        }
    }
}
