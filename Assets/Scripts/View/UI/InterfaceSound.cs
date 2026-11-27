using System;
using AbyssTogether.Keys;

namespace AbyssTogether.View
{
    // Screens cannot see the audio service; the bootstrap scene connects this once for the whole game.
    public static class InterfaceSound
    {
        public static event Action<SoundKey> Requested;

        public static void Play(SoundKey sound) => Requested?.Invoke(sound);
    }
}
