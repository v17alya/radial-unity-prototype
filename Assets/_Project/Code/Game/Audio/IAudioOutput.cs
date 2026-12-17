using UnityEngine;

namespace RadialPrototype.Game.Audio
{
    /// <summary>
    /// Where the game's sounds play: one-shots, a vortex loop and a music track.
    /// </summary>
    public interface IAudioOutput
    {
        void PlayOnce(AudioClip clip, float volume, float pitch);

        /// <summary>
        /// Starts the clip looping on the given channel if it is not already playing there.
        /// </summary>
        void Loop(AudioChannel channel, AudioClip clip);

        void SetVolume(AudioChannel channel, float volume);
    }
}
