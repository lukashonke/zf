using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>Prices: Content/prices.json, a list with one entry per prefab.</summary>
    public static partial class ContentDatabase
    {
        public const string PricesFile = "prices.json";

        // The checked file text: every level parses its own copy, because unlocking a prefab changes its entry.
        private static string pricesText;

        /// <summary>A new copy of the prices by prefab.</summary>
        public static Dictionary<PrefabIds, PriceDef> CreatePrices()
        {
            if (pricesText == null) Load();
            return ContentJson.Deserialize<List<PriceDef>>(pricesText).ToDictionary(p => p.prefabId);
        }

        /// <summary>The file text when it parses and checks out, otherwise null with the problems added to errors.</summary>
        private static string LoadPrices(List<string> errors)
        {
            var prices = LoadFile<List<PriceDef>>(PricesFile, errors);
            if (prices == null) return null;
            var before = errors.Count;
            foreach (var group in prices.GroupBy(p => p.prefabId).Where(g => g.Count() > 1))
                errors.Add($"{PricesFile}: prefab {group.Key} is listed {group.Count()} times.");
            return errors.Count == before ? File.ReadAllText(Path.Combine(Root, PricesFile)) : null;
        }
    }
}
