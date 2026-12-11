using System;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    /// <summary>
    /// The build menu (bottom bar in UI) of the current level, loaded from Content/build-menu.json, and construction tuning.
    /// </summary>
    [CreateAssetMenu(fileName = "Build Settings", menuName = "Gama/Configuration/Build Settings")]
    public class BuildingSettings : ScriptableObject
    {
        public float automaticConstructionSpeedMul = 1f;

        [NonSerialized] public BuildMenuCategory[] Items;

        [NonSerialized] public ILookup<PrefabIds, BuildMenuItem> ItemsLookup;

        /// <summary>
        /// Gives the level a fresh build menu from content. Price Settings overrides the price, sell value and build
        /// duration of every item whose prefab it lists.
        /// </summary>
        public void LoadMenu()
        {
            Items = ContentDatabase.CreateBuildMenu();
            ItemsLookup = Items.SelectMany(s => s.items).ToLookup(s => s.id);

            foreach (BuildMenuItem item in Items.SelectMany(s => s.items))
            {
                var costs = Gamesystem.Instance.priceSettings.GetCosts(item.id);
                if (costs != null)
                {
                    item.priceItems = costs.buyCosts.ToArray();
                    item.sellItems = costs.sellReceive.ToArray();
                    item.buildDuration = Gamestatus.Instance.GetBaseItemBuildDuration(item.id);
                }
            }
        }
    }
}
