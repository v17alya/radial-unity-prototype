using UnityEngine;

namespace RadialPrototype.Game.Audio
{
    /// <summary>
    /// The game's clips and how loud and how often they play.
    /// </summary>
    [CreateAssetMenu(menuName = GameMenus.Root + "Audio Config", fileName = nameof(AudioConfig))]
    public sealed class AudioConfig : ScriptableObject
    {
        [SerializeField]
        [Tooltip("Plays on a tap that launches a run or closes an end screen.")]
        private AudioClip? _tap;

        [SerializeField]
        [Tooltip("Plays per swallowed piece, higher with every piece of a combo.")]
        private AudioClip? _swallow;

        [SerializeField]
        [Tooltip("Plays when the balloon is hit.")]
        private AudioClip? _hit;

        [SerializeField]
        [Tooltip("The jingle of a lost run, played with the hit.")]
        private AudioClip? _lose;

        [SerializeField]
        [Tooltip("Plays when the balloon reaches the finish.")]
        private AudioClip? _win;

        [SerializeField]
        [Tooltip("Loops while the vortex is dragged during a run.")]
        private AudioClip? _vortexLoop;

        [SerializeField]
        [Tooltip("Loops all the time behind the game.")]
        private AudioClip? _music;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Music volume at rest.")]
        private float _musicVolume = 0.45f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Share of the music volume left while pieces are being swallowed.")]
        private float _musicDuck = 0.6f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Vortex loop volume while the vortex is dragged.")]
        private float _loopVolume = 0.25f;

        [SerializeField]
        [Range(0f, 1f)]
        [Tooltip("Volume of every one-shot sound.")]
        private float _sfxVolume = 0.8f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Shortest gap between two swallow sounds, seconds; pieces swallowed in between still raise the pitch.")]
        private float _swallowInterval = 0.06f;

        [SerializeField]
        [Min(0f)]
        [Tooltip("Pitch added per swallowed piece of a combo.")]
        private float _pitchStep = 0.02f;

        [SerializeField]
        [Min(1f)]
        [Tooltip("Highest swallow pitch.")]
        private float _maxPitch = 1.8f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Seconds without a swallow that end a combo and bring the pitch back.")]
        private float _comboWindow = 0.4f;

        [SerializeField]
        [Min(0.01f)]
        [Tooltip("Seconds the music and the loop take to fade to a new volume.")]
        private float _fadeTime = 0.3f;

        public AudioClip? Tap => _tap;

        public AudioClip? Swallow => _swallow;

        public AudioClip? Hit => _hit;

        public AudioClip? Lose => _lose;

        public AudioClip? Win => _win;

        public AudioClip? VortexLoop => _vortexLoop;

        public AudioClip? Music => _music;

        public float MusicVolume => _musicVolume;

        public float MusicDuck => _musicDuck;

        public float LoopVolume => _loopVolume;

        public float SfxVolume => _sfxVolume;

        public float SwallowInterval => _swallowInterval;

        public float PitchStep => _pitchStep;

        public float MaxPitch => _maxPitch;

        public float ComboWindow => _comboWindow;

        public float FadeTime => _fadeTime;
    }
}
