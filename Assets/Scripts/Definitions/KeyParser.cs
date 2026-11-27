using System;

namespace AbyssTogether.Definitions
{
    // Game data names effects and targets with strings; this turns them into keys in one place.
    internal static class KeyParser
    {
        public static T Parse<T>(string name) where T : struct, Enum => (T)Enum.Parse(typeof(T), name);
    }
}
