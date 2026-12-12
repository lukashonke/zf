using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Common.Attributes;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>
    /// What building a prefab costs: one entry of Content/prices.json. Every build menu item of the prefab and every
    /// construction of it uses this price; a prefab without an entry is free, instant in the menu and never locked.
    /// </summary>
    [Serializable]
    public class PriceDef
    {
        [PrefabId] public string prefabId;

        public List<ItemCost> buyCosts = new List<ItemCost>();

        /// <summary>What the player gets back when they destroy a built one.</summary>
        public List<ItemCost> sellReceive = new List<ItemCost>();

        /// <summary>The prefab cannot be built until research unlocks it (Gamestatus.Unlock).</summary>
        public bool needsUnlocking;

        /// <summary>Seconds to build, before the build speed upgrades (Gamestatus.GetBaseItemBuildDuration).</summary>
        public float buildDuration = 1f;
    }
}
