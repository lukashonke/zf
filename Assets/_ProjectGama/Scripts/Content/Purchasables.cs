using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Newtonsoft.Json;
using UnityEngine;
using Assets._ProjectGama.Scripts.Common.Attributes;

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>Something the player can buy: an upgrade, a research item, a build order. Stored in Content/purchasables/&lt;id&gt;.json.</summary>
    [Serializable]
    public abstract class PurchasableDef
    {
        /// <summary>The file name without .json; not written into the file.</summary>
        [NonSerialized] public string id;

        public string name;
        public string shortDescription;
        public string longDescription;
        public Sprite icon;

        /// <summary>Prefabs the player must have unlocked.</summary>
        [PrefabId] public List<string> requiresUnlocked = new List<string>();
        /// <summary>Ids of purchasables; the player must own one of them.</summary>
        public List<string> requiresPurchased = new List<string>();
        /// <summary>Ids of purchasables; owning any of them locks this one.</summary>
        public List<string> disabledPurchases = new List<string>();
        /// <summary>Buildings the player must have built, all of them.</summary>
        [PrefabId] public List<string> requiresBuiltBuildings = new List<string>();

        public virtual void Apply(Entity entity)
        {
        }

        public override string ToString() => id;
    }

    /// <summary>Changes stats, adds effects or unlocks prefabs, for the buyer or for every entity of some prefabs.</summary>
    [Serializable]
    public class UpgradeDef : PurchasableDef
    {
        public bool canBuyOnlyOneGlobally;
        /// <summary>Can be bought only while the player has one of these soldiers.</summary>
        [PrefabId] public List<string> requiresBuiltSoldier = new List<string>();
        public UpgradeTarget target;
        /// <summary>When the target is not the buyer: the prefabs that receive the upgrade; empty means all.</summary>
        [PrefabId] public HashSet<string> filterTargetPrefabIds = new HashSet<string>();
        public List<StatChange> statChanges = new List<StatChange>();
        public List<UpgradeEffect> upgradeEffects = new List<UpgradeEffect>();
        [PrefabId] public List<string> unlocks = new List<string>();

        public override void Apply(Entity entity)
        {
            if (entity != null && filterTargetPrefabIds.Any() && !filterTargetPrefabIds.Contains(entity.prefabId))
                return;
            foreach (var statChange in statChanges) statChange.Apply(entity);
            foreach (var effect in upgradeEffects) effect.Apply(entity);
            if (unlocks.Any())
            {
                foreach (var unlock in unlocks)
                    if (Gamestatus.Instance.IsLocked(unlock))
                        Gamestatus.Instance.Unlock(unlock);
                Gamesystem.Instance.GameobjectSelector.RedrawSelection();
            }
        }
    }

    /// <summary>Who receives an upgrade's effects.</summary>
    public enum UpgradeTarget
    {
        EntityWhoBoughtUpgrade,
        AllCurrentAndFutureEntities,
        AllCurrentEntities,
    }

    /// <summary>One of the tiered upgrades of a single entity, such as a trap.</summary>
    [Serializable]
    public class EntityUpgradeDef : PurchasableDef
    {
        /// <summary>0 = low tier, 1 = mid tier, 2 = top tier.</summary>
        public int upgradeIndex;
        public UpgradeBranch upgradeBranch;
        public List<StatChange> statChanges = new List<StatChange>();
        public List<UpgradeEffect> upgradeEffects = new List<UpgradeEffect>();

        public override void Apply(Entity entity)
        {
            foreach (var statChange in statChanges) statChange.Apply(entity);
            foreach (var effect in upgradeEffects) effect.Apply(entity);
        }
    }

    /// <summary>Orders a building to produce a unit.</summary>
    [Serializable]
    public class BuildOrderDef : PurchasableDef
    {
        [PrefabId] public string prefab;
    }

    /// <summary>Unlocks prefabs and does nothing else.</summary>
    [Serializable]
    public class UnlockDef : PurchasableDef
    {
        [PrefabId] public List<string> unlocks = new List<string>();
    }
}

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>What one prefab offers in its action grid. Content/purchasable-settings.json holds a list of these.</summary>
    [Serializable]
    public class PrefabPurchasablesDef
    {
        [PrefabId] public string prefabId;
        public List<PurchasableOfferDef> purchasables = new List<PurchasableOfferDef>();
    }

    [Serializable]
    public class PurchasableOfferDef
    {
        /// <summary>Id of the purchasable.</summary>
        public string purchasable;

        public PurchasableDef Purchasable => ContentDatabase.GetPurchasable(purchasable);
        /// <summary>Position in the action grid: 0 top left, 3 top right, 8 bottom left, 11 bottom right. Ignored for entity upgrades.</summary>
        public int slot;
        /// <summary>Ignored for build orders.</summary>
        public List<Mono.Building.ItemCost> buyCosts = new List<Mono.Building.ItemCost>();
        /// <summary>Seconds; ignored for build orders.</summary>
        public float buyDuration;
    }
}

namespace Assets._ProjectGama.Scripts.Content
{
    /// <summary>Saves a reference to a purchasable as its id, for save games.</summary>
    public class PurchasableIdConverter : JsonConverter<PurchasableDef>
    {
        public override void WriteJson(JsonWriter writer, PurchasableDef value, JsonSerializer serializer) => writer.WriteValue(value.id);

        public override PurchasableDef ReadJson(JsonReader reader, Type objectType, PurchasableDef existingValue, bool hasExistingValue, JsonSerializer serializer) =>
            reader.TokenType == JsonToken.Null ? null : ContentDatabase.GetPurchasable((string) reader.Value);
    }
}
