using System;
using System.Collections.Generic;

namespace InsaneScatterbrain.Extensions
{
    public static class ListExtensions
    {
        /// <summary>
        /// Randomly shuffles the elements of the list around.
        /// </summary>
        /// <param name="list">The list.</param>
        /// <param name="random">The random instance used to shuffle.</param>
        /// <typeparam name="T">The list type.</typeparam>
        public static void Shuffle<T>(this IList<T> list, Random random)
        {
            for (var i = list.Count - 1; i > 1; --i)
            {
                var randomIndex = random.Next(0, i + 1);  
                var randomValue = list[randomIndex];  
                list[randomIndex] = list[i];  
                list[i] = randomValue;
            }  
        }
    }
}