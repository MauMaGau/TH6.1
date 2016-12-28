namespace Mars.Utility
{
    using System.Collections.Generic;
    using System.Linq;

    public static class DictionaryExtension
    {
        public static bool ContentEquals<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, Dictionary<TKey, TValue> otherDictionary)
        {
            return (otherDictionary ?? new Dictionary<TKey, TValue>())
                .OrderBy(kvp => kvp.Key)
                .SequenceEqual((dictionary ?? new Dictionary<TKey, TValue>())
                                    .OrderBy(kvp => kvp.Key));
        }

        public static bool KeysEqual<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, Dictionary<TKey, TValue> otherDictionary)
        {
            if (dictionary.Count != otherDictionary.Count)
            {
                return false;
            }

            foreach (var kvp in dictionary)
            {
                if (!otherDictionary.ContainsKey(kvp.Key))
                {
                    return false;
                }
            }

            return true;
        }

    }
}
