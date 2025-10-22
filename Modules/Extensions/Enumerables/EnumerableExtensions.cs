using System;
using System.Collections.Generic;

namespace Modules.Extensions
{
    public static class EnumerableExtensions
    {
        public static IEnumerable<T> AsEnumerable<T>(this T obj)
        {
            yield return obj;
        }

        public static T GetRandom<T>(this T[] array)
        {
            var random = new Random();
            return array[random.Next(0, array.Length)];
        }

        public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
        {
            foreach (var val in collection)
            {
                action?.Invoke(val);
            }
        }
    }
}