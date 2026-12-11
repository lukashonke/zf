using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Scriptable;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.Utilities;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Scenarios
{
    public class StartSettings : SerializedMonoBehaviour
    {
        [JsonProperty] [TabGroup("Start stuff")] [Title("Predefined upgrades")]
        public List<PrebuiltUpgrades> prebuiltTrapUpgrades = new List<PrebuiltUpgrades>();

        [JsonProperty] [TabGroup("Start stuff")] [Title("Predefined orders to spawned workers.")]
        public List<InitialWorkerOrder> workerOrders = new List<InitialWorkerOrder>();

        public ScenarioAddResources startingResources;

        [Title("Use custom population limit boost - free pop limit you have without building any houses")]
        public bool useCustomPopulationLimitBoost = false;

        [ShowIf("useCustomPopulationLimitBoost")]
        public int customPopulationLimitBoostValue = 10;

        public List<PrefabIds> lockedBuilds = new List<PrefabIds>();

        [NonSerialized] private HashSet<PrefabIds> lockedBuildsHashset;

        private List<AttackWave> attackWavesCopy;

        public void Start()
        {
            startingResources?.Trigger();
            
            ApplyOnStart();
        }

        /// <summary>
        /// Creates predefined rooms in this level
        /// </summary>
        public void ApplyOnStart()
        {
            foreach (var order in workerOrders)
            {
                if (order.worker != null && order.worker.GetEntity() is Worker worker && (worker.focus == WorkerFocus.None || worker.focus == WorkerFocus.TransportAndBuild))
                {
                    worker.SetWorkFocus(order.focus);

                    if (worker.focus == WorkerFocus.ReloadTraps)
                    {
                        foreach (GameObject o in order.trapsToReload)
                        {
                            if (o.GetEntity() != null && o.GetEntity() is Trap trap)
                            {
                                worker.ForceReloadTrap(trap, false, true);
                            }
                        }
                    }
                }
            }

            foreach (PrebuiltUpgrades prebuiltTrapUpgrade in prebuiltTrapUpgrades)
            {
                var allUpgrades = prebuiltTrapUpgrade.trap.GetAvailableUpgrades();

                foreach (string s in prebuiltTrapUpgrade.upgrades)
                {
                    var buyUpgrade = allUpgrades.FirstOrDefault(u => u.Purchasable.name == s);

                    if (buyUpgrade != null)
                    {
                        prebuiltTrapUpgrade.trap.BuyAndApplyUpgrade(buyUpgrade, payCost: false);
                    }
                }
            }
        }

        public bool IsLockedInThisScene(PrefabIds prefabIds)
        {
            if (lockedBuildsHashset == null) lockedBuildsHashset = System.Linq.Enumerable.ToHashSet(lockedBuilds);
            
            return lockedBuildsHashset.Contains(prefabIds);
        }
    }
}
