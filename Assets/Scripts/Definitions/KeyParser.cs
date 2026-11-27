using System;

namespace AbyssTogether.Definitions
{
    internal static class KeyParser
    {
        public static T Parse<T>(string name) where T : struct, Enum => (T)Enum.Parse(typeof(T), name);
    }
}
