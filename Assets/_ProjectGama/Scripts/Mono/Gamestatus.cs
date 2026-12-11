using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Mono.Entities.Structures.Buildings;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Mono.Storages;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using FunkyCode;
using Michsky.UI.ModernUIPack;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// handles UI information and game resource management (wood, money, etc)
    /// </summary>
    public class  Gamestatus : MonoBehaviour
    {
        public static Gamestatus Instance;

        /// <summary>Ids of researched upgrades (Content/purchasables) that apply to many entities.</summary>
        public List<string> globalUpgrades = new List<string>();

        public int activityPointsIncludingKilling;
        public int activityPointsNoKilling = 0;

        public int playerPopulation;
        public int populationLimit;

        public int currentBuildCapacityTokens;

        public Dictionary<GameResource, ResourceMetadata> resourceMetadata = new Dictionary<GameResource, ResourceMetadata>();
        
        public Dictionary<GameResource, int> resources = new Dictionary<GameResource, int>();
        public Dictionary<GameResource, int> resourceLimits = new Dictionary<GameResource, int>();
        public Dictionary<GameResource, GameObject> resourceObjects = new Dictionary<GameResource, GameObject>();

        public Dictionary<(PrefabIds, ZombieCorpseDamage), int> storedZombies = new Dictionary<(PrefabIds, ZombieCorpseDamage), int>();

        public List<Incomes> incomes = new List<Incomes>();
        
        /// <summary>This level's copy of Content/prices.json; research unlocks prefabs in it.</summary>
        public Dictionary<PrefabIds, PriceDef> currentCosts = new Dictionary<PrefabIds, PriceDef>();
        
        private GameObject openedZombieStorageItem;

        public EnvironmentState environmentState;

        public string displayEnvironmentStateName;
        public int displayEnvironmentStateCountdown;
        public Color displayEnvironmentStateColor;
        public Sprite displayEnvironmentStateIcon;

        void OnEnable()
        {
            Instance = this;

            foreach (GameResource o in Enum.GetValues(typeof(GameResource)))
            {
                var go = Gamesystem.Instance.MapEditor.topResourcesPanel.transform.Find("Resources_" + o);

                TextMeshProUGUI uiPanelText = null;
                TextMeshProUGUI uiPanelLimitText = null;
                if (go != null)
                {
                    uiPanelText = go.transform.Find("Amount").GetComponent<TextMeshProUGUI>();
                    uiPanelLimitText = go.transform.Find("Limit").GetComponent<TextMeshProUGUI>();
                }
                
                TradeItem tradeSettings = Gamesystem.Instance.resourceSettings.resources.FirstOrDefault(t => t.resource == o);
                
                resources.Add(o, 0);
                resourceLimits.Add(o, tradeSettings?.initialLimitInStorage ?? 0);
                resourceMetadata.Add(o, new ResourceMetadata()
                {
                    tradeSettings = new TradeItem(),
                    uiPanelAmountInfo = uiPanelText,
                    uiPanelLimitInfo = uiPanelLimitText
                });
            }

            //AddResource(10000, GameResource.Money, false);

            resourceMetadata[GameResource.Wood].tradeSettings.priceFor1WhenBoughtForMoney = 5;
            resourceMetadata[GameResource.Stone].tradeSettings.priceFor1WhenBoughtForMoney = 10;
            
            resourceMetadata[GameResource.Iron].tradeSettings.priceFor1WhenBoughtForMoney = 100;

            resourceMetadata[GameResource.ImprovedArrow].tradeSettings.priceFor1WhenBoughtForMoney = 1;
            resourceMetadata[GameResource.ImprovedArrow].tradeSettings.slotTaken = 1;

            resourceMetadata[GameResource.ImprovedStoneBullet].tradeSettings.priceFor1WhenBoughtForMoney = 2;
            resourceMetadata[GameResource.ImprovedStoneBullet].tradeSettings.slotTaken = 1;

            resourceMetadata[GameResource.ImprovedIronBullet].tradeSettings.priceFor1WhenBoughtForMoney = 4;
            resourceMetadata[GameResource.ImprovedIronBullet].tradeSettings.slotTaken = 1;
        }

        public void Awake()
        {
            currentCosts = ContentDatabase.CreatePrices();
        }

        public void Start()
        {
            InitializeReferences();

            StartCoroutine(UpdateStatusTexts());
            StartCoroutine(UpdateEnvironmentTexts());

            UpdatePopulationLimit();
        }

        public void InitializeReferences()
        {
            resourceObjects.Clear();

            var resourcesGo = Gamesystem.Instance.MapEditor.resourcesPanelContent;
            foreach (KeyValuePair<GameResource, int> kp in resources)
            {
                var child = resourcesGo.GetChildrenWithName($"Resource_{kp.Key.ToString()}");

                if (child != null && child.Length > 0)
                {
                    resourceObjects.Add(kp.Key, child[0].gameObject);
                }
            }

            foreach (var resourceSettings in Gamesystem.Instance.resourceSettings.resources)
            {
                resourceMetadata[resourceSettings.resource].tradeSettings = resourceSettings;

                AddResourceToStorage(resourceSettings.initialAmount, resourceSettings.resource);

                resources[resourceSettings.resource] = resourceSettings.initialAmount;
            }
        }

        public void OnBuildStorage(StorageBox box)
        {
            if (box.prefabId == PrefabIds.StorageBox || box.prefabId == PrefabIds.LargeStorageBox)
            {
                var count = GameobjectHolder.Instance.storages.Count(s =>
                    s.prefabId == PrefabIds.StorageBox || s.prefabId == PrefabIds.LargeStorageBox);

                if (count == 1) // on build first storage - transfer there initial resources for this level
                {
                    foreach (var resourceSettings in Gamesystem.Instance.resourceSettings.resources)
                    {
                        AddResourceToStorage(resourceSettings.initialAmount, resourceSettings.resource);

                        resources[resourceSettings.resource] = resourceSettings.initialAmount;
                    }
                }
            }
        }

        public void AddActivityPoints(int points, bool forKilling)
        {
            if (points == 0) return;

            if (Time.time < 3f) // workaround - no adding of a.p. on already spawned stuff
            {
                return;
            }

            activityPointsIncludingKilling += points;

            if (!forKilling)
            {
                activityPointsNoKilling += points;
            }
        }

        private void RemoveFromStorageBoxes(int ammount, GameResource resource)
        {
            if (resource == GameResource.Money) return;

            int toRemove = ammount;
            foreach (var storage in GameobjectHolder.Instance.storages.Where(r => r.ResourcesStoredCountToGlobalResources()))
            {
                toRemove -= storage.RemoveResourceFromStorage(resource, ammount);
                if (toRemove <= 0) break;
            }
        }

        /// <summary>
        /// returns how much was NOT added because it could not fit any storage capacity
        /// </summary>
        private int AddResourceToStorage(int ammount, GameResource resource)
        {
            if (resource == GameResource.Money) return 0;

            int toAdd = ammount;

            foreach (var storage in GameobjectHolder.Instance.storages.Where(r => r.ResourcesStoredCountToGlobalResources()))
            {
                toAdd -= storage.AddResourceToStorage(resource, ammount);
                if (toAdd <= 0) break;
            }

            return toAdd;
        }

        /// <summary>
        /// consumes amount of resources of specified type
        /// </summary>
        /// <param name="priceToPay">how much to pay</param>
        /// <param name="force">if false, only buys if player has enought resources</param>
        /// <param name="resourceToPayWith">what type of resource to use for paying</param>
        /// <returns>true if successful, false if not enought resource and !force</returns>
        public bool Pay(int priceToPay, bool force=false, GameResource resourceToPayWith=GameResource.Money)
        {
            if (force || HasResource(priceToPay, resourceToPayWith))
            {
                RemoveFromStorageBoxes(priceToPay, resourceToPayWith);

                resources[resourceToPayWith] -= priceToPay;

                UpdateCurrentResources(false);

                Gamesystem.Instance.GamespaceCanvas.AddResourceInfoMessage(resourceToPayWith, -priceToPay);
                return true;
            }

            return false;
        }

        public bool HasResource(int ammount, GameResource resource=GameResource.Money)
        {
            if (resources[resource] >= ammount)
            {
                return true;
            }

            return false;
        }

        public void AddResource(int ammount, GameResource resourceToAdd=GameResource.Money, bool updateResources=true, bool addToStorageBoxes=false)
        {
            var limit = GetResourceCapacityLimit(resourceToAdd);

            var toAdd = ammount;
            if (limit > 0)
            {
                if (resources[resourceToAdd] + toAdd > limit)
                {
                    toAdd = limit - resources[resourceToAdd];
                }
            }

            if (toAdd <= 0) return;
            
            if (addToStorageBoxes)
            {
                var notAdded = AddResourceToStorage(ammount, resourceToAdd);
                toAdd = ammount - notAdded;
            }

            AddActivityPoints(resourceMetadata[resourceToAdd].tradeSettings.activityPointPerResource * toAdd, false);

            resources[resourceToAdd] += toAdd;
            if (updateResources)
            {
                UpdateCurrentResources(false);
                Gamesystem.Instance.GamespaceCanvas.AddResourceInfoMessage(resourceToAdd, toAdd);
            }
        }

        public void RemoveResource(int money, GameResource resource=GameResource.Money, bool updateResources=true, bool removeFromStorageBoxes=false)
        {
            resources[resource] -= money;

            if (removeFromStorageBoxes)
            {
                RemoveFromStorageBoxes(money, resource);
            }

            if (updateResources)
            {
                UpdateCurrentResources(false);
                Gamesystem.Instance.GamespaceCanvas.AddResourceInfoMessage(resource, -money);
            }
        }

        public void AddZombieCorpse(PrefabIds zombieId, ZombieCorpseDamage zombieCorpseDamageType, int count)
        {
            if (!storedZombies.ContainsKey((zombieId, zombieCorpseDamageType)))
            {
                storedZombies.Add((zombieId, zombieCorpseDamageType), 0);
            }
            
            storedZombies[(zombieId, zombieCorpseDamageType)] += count;

            UpdateCurrentResources(false);
        }

        public bool HasZombieCorpse(PrefabIds zombieId, ZombieCorpseDamage zombieCorpseDamageType, int count)
        {
            if (!storedZombies.ContainsKey((zombieId, zombieCorpseDamageType)))
            {
                storedZombies.Add((zombieId, zombieCorpseDamageType), 0);
            }
            
            return storedZombies[(zombieId, zombieCorpseDamageType)] >= count;
        }

        public void RemoveZombieCorpse(PrefabIds zombieId, ZombieCorpseDamage zombieCorpseDamageType, int count)
        {
            if (!storedZombies.ContainsKey((zombieId, zombieCorpseDamageType)))
            {
                storedZombies.Add((zombieId, zombieCorpseDamageType), 0);
            }
            
            storedZombies[(zombieId, zombieCorpseDamageType)] -= count;

            UpdateCurrentResources(false);
        }

        public bool HasAmmo(GameResource ammoType, int minRounds)
        {
            if (Gamesystem.Instance.MapEditor.noCostMode) return true;

            var stocked = resources[ammoType];

            if (stocked >= minRounds)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// either takes ammo from storage (if there is any ammo), or buys it for money
        /// </summary>
        /// <param name="ammoType">ammo type</param>
        /// <param name="maxRounds">how many rounds to take (ideally)</param>
        /// <param name="price">output - how much did it cost</param>
        /// <returns></returns>
        public int GetAmmo(GameResource ammoType, int maxRounds, int minRounds, out int price)
        {
            if (Gamesystem.Instance.MapEditor.noCostMode)
            {
                price = 0;
                return maxRounds;
            }

            var stocked = resources[ammoType];

            if (stocked >= maxRounds)
            {
                RemoveResource(maxRounds, ammoType, false, true);
                price = 0;
                return maxRounds;
            }

            if (stocked >= minRounds)
            {
                RemoveResource(minRounds, ammoType, false, true);
                price = 0;
                return minRounds;
            }

            price = 0;
            return 0;
        }

        /// <summary>
        /// called when Daytime starts
        /// </summary>
        public void OnDay()
        {
            foreach (var income in incomes)
            {
                AddResource(income.money, GameResource.Money, false, true);
            }
            UpdateCurrentResources(false);
        }

        public void UpdateCurrentResources(bool updateRatios)
        {
            //moneyText.text = $"{Utils.FormatMoney(resources[GameResource.Money])}g";
            Gamesystem.Instance.MapEditor.zombieStatusText.text = $"{activityPointsNoKilling} AP";

            if (playerPopulation >= populationLimit)
            {
                Gamesystem.Instance.MapEditor.populationText.color = Color.red;
                Gamesystem.Instance.MapEditor.populationText.text = $"{playerPopulation}/{populationLimit}";
            }
            else
            {
                Gamesystem.Instance.MapEditor.populationText.color = Color.white;
                Gamesystem.Instance.MapEditor.populationText.text = $"{playerPopulation}/{populationLimit}";
            }

            var buildCapacityLimit = Gamesystem.Instance.upgradableConstants.buildCapacityTokens;
            if (currentBuildCapacityTokens >= buildCapacityLimit)
            {
                Gamesystem.Instance.MapEditor.buildCapacityText.color = Color.red;
                Gamesystem.Instance.MapEditor.buildCapacityText.text = $"{currentBuildCapacityTokens}/{buildCapacityLimit}";
            }
            else
            {
                Gamesystem.Instance.MapEditor.buildCapacityText.color = Color.white;
                Gamesystem.Instance.MapEditor.buildCapacityText.text = $"{currentBuildCapacityTokens}/{buildCapacityLimit}";
            }

            foreach (var kp in resources)
            {
                TradeItem tradeSettings = Gamesystem.Instance.resourceSettings.resources.FirstOrDefault(t => t.resource == kp.Key);

                bool enableTrade = true;

                if (tradeSettings != null)
                {
                    if (!tradeSettings.visibleInResourcesOverview)
                    {
                        if(resourceObjects.ContainsKey(kp.Key)) resourceObjects[kp.Key].gameObject.SetActive(false);
                        continue;
                    }
                    else if (!tradeSettings.canBeBoughtForMoney)
                    {
                        enableTrade = false;
                    }
                }

                var metadata = resourceMetadata[kp.Key];
                var limit = GetResourceCapacityLimit(kp.Key);

                if (metadata.uiPanelAmountInfo != null)
                {
                    metadata.uiPanelAmountInfo.text = $"{kp.Value}";
                    if (limit <= 0)
                    {
                        metadata.uiPanelLimitInfo.enabled = false;
                    }
                    else
                    {
                        metadata.uiPanelLimitInfo.text = $"/{limit}";

                        if (limit <= kp.Value)
                        {
                            metadata.uiPanelAmountInfo.color = Color.red;
                            metadata.uiPanelLimitInfo.color = Color.red;
                        }
                        else
                        {
                            metadata.uiPanelAmountInfo.color = Color.white;
                            metadata.uiPanelLimitInfo.color = Color.white;
                        }
                    }
                }

                if (resourceObjects.ContainsKey(kp.Key))
                {
                    foreach (Transform child in resourceObjects[kp.Key].transform)
                    {
                        if (child.gameObject.name == "Value")
                        {
                            if (kp.Key == GameResource.Money)
                            {
                                child.gameObject.GetComponent<TextMeshProUGUI>().text = kp.Value.ToString() + $"g";
                            }
                            else
                            {
                                child.gameObject.GetComponent<TextMeshProUGUI>().text = kp.Value.ToString();
                            }
                        }
                        else if (updateRatios && child.gameObject.name == "Ratio")
                        {
                            if (tradeSettings != null)
                            {
                                child.gameObject.GetComponent<TextMeshProUGUI>().text = $"buy {tradeSettings.boughtAmountFirstButton} for {(resourceMetadata[kp.Key].tradeSettings.priceFor1WhenBoughtForMoney * tradeSettings.boughtAmountFirstButton)}g";
                            }
                            else
                            {
                                child.gameObject.GetComponent<TextMeshProUGUI>().text = $"buy 10 for {(resourceMetadata[kp.Key].tradeSettings.priceFor1WhenBoughtForMoney * 10)}g";
                            }
                        }

                        if (tradeSettings != null && child.gameObject.name == "Buy10")
                        {
                            child.gameObject.GetComponentInChildren<TextMeshProUGUI>().text = "+" + tradeSettings.boughtAmountFirstButton;
                        }

                        if (tradeSettings != null && child.gameObject.name == "Buy100")
                        {
                            child.gameObject.GetComponentInChildren<TextMeshProUGUI>().text = "+" + tradeSettings.boughtAmountSecondButton;
                        }

                        if (!enableTrade)
                        {
                            if (child.gameObject.name == "Ratio" || child.gameObject.name == "Buy10" ||
                                child.gameObject.name == "Buy100" || child.gameObject.name == "AutobuyToggle")
                            {
                                child.gameObject.SetActive(false);
                            }
                        }
                    }
                }
            }
        }

        public int GetResourceCapacityLimit(GameResource resource)
        {
            switch (resource)
            {
                case GameResource.Wood:
                    return resourceLimits[resource] + Gamesystem.Instance.upgradableConstants.woodCapacityAdd;
                case GameResource.Stone:
                    return resourceLimits[resource] + Gamesystem.Instance.upgradableConstants.stoneCapacityAdd;
                case GameResource.Explosium:
                    return resourceLimits[resource] + Gamesystem.Instance.upgradableConstants.explosiumCapacityAdd;
                case GameResource.DemonEssence:
                    return resourceLimits[resource] + Gamesystem.Instance.upgradableConstants.monsterEssenceCapacityAdd;
                case GameResource.Iron:
                    return resourceLimits[resource] + Gamesystem.Instance.upgradableConstants.ironCapacityAdd;
                default:
                    return resourceLimits[resource];
            }
        }

        public int GetFreeCapacityForResource(GameResource resource)
        {
            if (GetResourceCapacityLimit(resource) <= 0) return int.MaxValue;
            
            return GetResourceCapacityLimit(resource) - resources[resource];
        }

        private readonly WaitForSecondsRealtime updateStatusTextWait = new WaitForSecondsRealtime(1f);

        public IEnumerator UpdateStatusTexts()
        {
            UpdateCurrentResources(true);
            while (true)
            {
                UpdateCurrentResources(false);

                RecalculatePlayerPopulation();

                yield return updateStatusTextWait;
            }
        }
        
        public IEnumerator UpdateEnvironmentTexts()
        {
            var waiter = new WaitForSeconds(1f);
            while (true)
            {
                UpdateEnvironmentStateTexts();

                yield return waiter;
            }
        }

        public int GetBuyForMoneyRatio(string resource)
        {
            Enum.TryParse(resource, out GameResource val);

            return resourceMetadata[val].tradeSettings.priceFor1WhenBoughtForMoney;
        }

        public void Buy10ResourceForMoney(string resource)
        {
            Enum.TryParse(resource, out GameResource val);

            if(BuyResourceForMoney(resourceMetadata[val].tradeSettings.boughtAmountFirstButton, val))
            {
                MasterAudio.PlaySoundAndForget(Gamesystem.References.onBuyResourceSoundEffect);
            }
            else
            {
                MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
            }
        }

        public void Buy100ResourceForMoney(string resource)
        {
            Enum.TryParse(resource, out GameResource val);

            if (BuyResourceForMoney(resourceMetadata[val].tradeSettings.boughtAmountSecondButton, val))
            {
                MasterAudio.PlaySoundAndForget(Gamesystem.References.onBuyResourceSoundEffect);
            }
            else
            {
                MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
            }
        }

        public void OnPistolAmmoAutobuy(bool b) => OnAutobuy(b, GameResource.ImprovedStoneBullet);
        public void OnRifleAmmoAutobuy(bool b) => OnAutobuy(b, GameResource.ImprovedIronBullet);
        public void OnArrowAutobuy(bool b) => OnAutobuy(b, GameResource.ImprovedArrow);

        private void OnAutobuy(bool b, GameResource resource)
        {
            //resourceMetadata[resource].resourceAutobuy = b;

            MasterAudio.PlaySoundAndForget(Gamesystem.References.uiClickSoundEffect);
        }

        private bool BuyResourceForMoney(int amount, GameResource resource)
        {
            if (!GameobjectHolder.Instance.storages.Any(r => r.ResourcesStoredCountToGlobalResources()))
            {
                Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("You have no storage room", false);
                return false;
            }

            var price = amount * GetBuyForMoneyRatio(resource.ToString());
            if (HasResource(price, GameResource.Money))
            {
                // first add to storage boxes if capacity allows
                var notAdded = AddResourceToStorage(amount, resource);

                if (notAdded > 0)
                {
                    Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough storage capacity.", false);
                    return false;
                }

                Pay(price, false, GameResource.Money);

                AddResource(amount, resource, true);

                return true;
            }
            else
            {
                Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough money.", false);

                return false;
            }
        }

        public void RefreshTrapWorkers()
        {
            /*if (workersFreeToDoWork.Any())
            {
                foreach (Worker freeWorker in workersFreeToDoWork)
                {
                    freeWorker.RefreshWork();
                }
            }*/
        }

        public void OnZombieStorageItemCollapse(GameObject zombieGameobject)
        {
            GameObject toCollapse = null;
            GameObject toOpen = null;

            if (openedZombieStorageItem == zombieGameobject)
            {
                toCollapse = openedZombieStorageItem;
                toOpen = null;

                openedZombieStorageItem = null;
            }
            else if (openedZombieStorageItem != null)
            {
                toCollapse = openedZombieStorageItem;
                toOpen = zombieGameobject;
            }
            else
            {
                toOpen = zombieGameobject;
            }

            if (toCollapse != null)
            {
                var rect2 = toCollapse.GetComponent<RectTransform>();
                rect2.sizeDelta = new Vector2(rect2.sizeDelta.x, 80);

                toCollapse.transform.Find("HiddenControls").gameObject.SetActive(false);
            }

            if (toOpen != null)
            {
                var rect = toOpen.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(rect.sizeDelta.x, 150);

                toOpen.transform.Find("HiddenControls").gameObject.SetActive(true);

                openedZombieStorageItem = zombieGameobject;
            }

            // TODO skryvat i horizontal picker kdyz neni autobuy oznacen
        }

        public void RecalculatePlayerPopulation()
        {
            if (Gamesystem.Instance.resourceSettings.automaticWorkerManagement)
            {
                playerPopulation = GameobjectHolder.Instance.players.Count(p => p != null && p.isAlive && !(p is Worker));
            }
            else
            {
                playerPopulation = GameobjectHolder.Instance.players.Count(p => p != null && p.isAlive);    
            }

            UpdatePopulationInfo();
        }

        public void OnEntityCreated(Entity entity)
        {
            currentBuildCapacityTokens += entity.buildCapacityTokens;
        }

        public void OnEntityDestroyed(Entity entity)
        {
            currentBuildCapacityTokens -= entity.buildCapacityTokens;
        }
        
        public void OnConstructionEntityCreated(ConstructionEntity cEntity)
        {
            var entity = cEntity.prefab.GetEntityIncludeParent();
            
            currentBuildCapacityTokens += entity.buildCapacityTokens;
        }

        public void OnConstructionEntityDestroyed(ConstructionEntity cEntity)
        {
            var entity = cEntity.prefab.GetEntityIncludeParent();
            
            currentBuildCapacityTokens -= entity.buildCapacityTokens;
        }

        public int GetFreeBuildCapacityTokens()
        {
            return Gamesystem.Instance.upgradableConstants.buildCapacityTokens - currentBuildCapacityTokens;
        }

        public int GetResourceStorageCapacity()
        {
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(StorageBox)))
            {
                return GameobjectHolder.Instance.structures[typeof(StorageBox)].Sum(s => ((StorageBox) s).capacity);
            }
            
            return 0;
        }

        private void UpdatePopulationInfo()
        {
        }

        public void OnBedsChange()
        {
        }

        public void OnCropFieldChange()
        {
        }

        public void UpdatePopulationLimit()
        {
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(Cottage)))
            {
                populationLimit = GameobjectHolder.Instance.structures[typeof(Cottage)].Where(b => b != null && b.isAlive).Sum(c => ((Cottage)c).GetPopulationLimitGenerate()) + GetInitialPopulationLimit();
            }
            else
            {
                populationLimit = GetInitialPopulationLimit();
            }

            UpdatePopulationInfo();
        }

        public int GetInitialPopulationLimit()
        {
            if (Gamesystem.Instance.StartSettings.useCustomPopulationLimitBoost)
            {
                return Gamesystem.Instance.StartSettings.customPopulationLimitBoostValue;
            }

            return Gamesystem.Instance.resourceSettings.initialPopulationLimitBoost;
        }

        public int GetFreePopulationLimit(int populationInBuildQueue)
        {
            return populationLimit - playerPopulation - populationInBuildQueue;
        }

        public void AddGlobalUpgrade(UpgradeDef upgrade, bool apply=true, Entity noApply=null)
        {
            globalUpgrades.Add(upgrade.id);

            if (apply 
                && (upgrade.target == UpgradeTarget.AllCurrentEntities || upgrade.target == UpgradeTarget.AllCurrentAndFutureEntities) && upgrade.filterTargetPrefabIds.Any())
            {
                foreach (Entity entity in GameobjectHolder.Instance.references.Values)
                {
                    if (upgrade.filterTargetPrefabIds.Contains(entity.prefabId))
                    {
                        if (noApply == entity) continue;

                        ApplyGlobalUpgrade(entity, upgrade);
                    }
                }
            }
        }

        public bool CanAddGlobalUpgrade(UpgradeDef upgrade)
        {
            return !globalUpgrades.Contains(upgrade.id);
        }

        public bool IsGlobalUpgradeResearched(UpgradeDef upgrade)
        {
            return globalUpgrades.Contains(upgrade.id);
        }

        public void OnSpawn(Entity e)
        {
            if (e == null || !e.CanReceiveGlobalUpgrade()) return;
            
            foreach (var upgrade in globalUpgrades.Select(ContentDatabase.Get<UpgradeDef>))
            {
                if (upgrade.target == UpgradeTarget.AllCurrentAndFutureEntities)
                {
                    if (upgrade.filterTargetPrefabIds.Contains(e.prefabId))
                    {
                        ApplyGlobalUpgrade(e, upgrade);
                    }
                }
            }
        }

        public void ApplyGlobalUpgrade(Entity e, UpgradeDef upgrade)
        {
            upgrade.Apply(e);
        }

        public bool CanMine(GameResource resource)
        {
            switch (resource)
            {
                case GameResource.Iron:
                case GameResource.Explosium:
                case GameResource.DemonEssence:
                case GameResource.Wood:
                case GameResource.Stone:
                {
                    if(Gamesystem.Instance.GameobjectHolder.structures.TryGetValue(typeof(StorageBox), out var smallBoxes))
                    {
                        return smallBoxes.Any(sb => ((StorageBox) sb).CanCollectResource(resource));
                    }

                    return false;
                }
            }

            return true;
        }

        public void Unlock(PrefabIds id)
        {
            if (currentCosts.ContainsKey(id))
            {
                currentCosts[id].needsUnlocking = false;
            }
        }

        private HashSet<string> appliedUpgradeIds = new HashSet<string>();
        public void ApplyUpgradeId(PurchasableDef purchasable)
        {
            appliedUpgradeIds.Add(purchasable.id);
        }

        public bool HasAppliedUpgradeId(string id)
        {
            return appliedUpgradeIds.Contains(id);
        }

        public bool IsLocked(PrefabIds id)
        {
            if (Gamesystem.Instance.StartSettings.IsLockedInThisScene(id))
            {
                return true;
            }
            
            if (currentCosts.ContainsKey(id))
            {
                return currentCosts[id].needsUnlocking;
            }

            return false;
        }

        public void UnlockAll()
        {
            foreach (var kp in currentCosts)
            {
                if (kp.Value.needsUnlocking)
                {
                    Unlock(kp.Key);
                }
            }
        }

        public float GetBaseItemBuildDuration(PrefabIds id)
        {
            if (Constants.InstantBuild) return 0.5f;
            
            if (currentCosts.ContainsKey(id))
            {
                var baseDuration = currentCosts[id].buildDuration;
                
                switch (id.GetPrefabIdType())
                {
                    case PrefabIdType.Worker:
                        baseDuration *= Gamesystem.Instance.upgradableConstants.workerBuildSpeedMul;
                        break;
                    case PrefabIdType.Soldier:
                        baseDuration *= Gamesystem.Instance.upgradableConstants.soldierBuildSpeedMul;
                        break;
                    case PrefabIdType.Trap:
                        baseDuration *= Gamesystem.Instance.upgradableConstants.trapBuildSpeedMul;
                        break;
                    case PrefabIdType.Wall:
                        baseDuration *= Gamesystem.Instance.upgradableConstants.wallBuildSpeedMul;
                        break;
                    case PrefabIdType.Building:
                        baseDuration *= Gamesystem.Instance.upgradableConstants.buildingBuildSpeedMul;
                        break;
                    case PrefabIdType.Bait:
                        baseDuration *= Gamesystem.Instance.upgradableConstants.baitBuildSpeedMul;
                        break;
                }

                return baseDuration * Gamesystem.Instance.upgradableConstants.allBuildSpeedMul;
            }

            return 1f;
        }

        private List<AttackPathVisualisers> currentPathVisualisers;

        public void SetEnvironmentState(EnvironmentState state, string displayName, int displayCountdown, Color color, Sprite icon, Color? blinkColor, float blinkDuration, List<EnvironmentStateDescriptors> environmentStateIcons, List<AttackPathVisualisers> attackPathVisualisersList)
        {
            if (currentPathVisualisers != null)
            {
                foreach (var visualiser in currentPathVisualisers)
                {
                    if (visualiser.spawnedInstance != null)
                    {
                        Destroy(visualiser.spawnedInstance);
                    } 
                }
            }
            
            var prev = this.environmentState;

            if (blinkColor.HasValue)
            {
                StartCoroutine(BlinkColor(
                    Gamesystem.Instance.visualSettings.environmentStateSettings[prev].lightColor, 
                    blinkColor.Value, blinkDuration, 
                    Gamesystem.Instance.visualSettings.environmentStateSettings[state].lightColor, 1f));
            }
            else
            {
                StartCoroutine(SetDarknessColor(Gamesystem.Instance.visualSettings.environmentStateSettings[prev].lightColor, Gamesystem.Instance.visualSettings.environmentStateSettings[state].lightColor, 1f));
            }
                
            this.environmentState = state;
            this.displayEnvironmentStateName = displayName;
            this.displayEnvironmentStateCountdown = displayCountdown;
            this.displayEnvironmentStateColor = color;
            this.displayEnvironmentStateIcon = icon;

            var iconsParent = Gamesystem.Instance.MapEditor.environmentStateIconPrefab.transform.parent;
            
            foreach (Transform i in iconsParent)
            {
                if (i.gameObject.IsActive())
                {
                    Destroy(i.gameObject);
                }
            }

            if (environmentStateIcons != null)
            {
                foreach (var stateIcon in environmentStateIcons)
                {
                    var prefab = Instantiate(Gamesystem.Instance.MapEditor.environmentStateIconPrefab, iconsParent);
                    prefab.GetComponent<Image>().sprite = stateIcon.icon;
                    prefab.GetComponent<Image>().enabled = true;

                    var btn = prefab.GetComponent<Button>();
                    
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() =>
                    {
                        Gamesystem.Instance.MapEditor.TogglePathVisualiser(stateIcon.simulatedMonsterClass);
                    });
                    
                    prefab.SetActive(true);
                }
            }

            if (attackPathVisualisersList != null)
            {
                currentPathVisualisers = new List<AttackPathVisualisers>();
                foreach (AttackPathVisualisers visualisers in attackPathVisualisersList)
                {
                    visualisers.spawnedInstance = Instantiate(visualisers.prefab, visualisers.spawnPosition, Quaternion.identity, Gamesystem.Instance.World.transform);
                    currentPathVisualisers.Add(visualisers);
                }
            }

            OnEnvironmentStateChange(state, prev);

            UpdateEnvironmentIcons();
        }

        private void UpdateEnvironmentIcons()
        {
            
        }
        
        private IEnumerator BlinkColor(Color fromColor, Color blinkColor, float blinkDuration, Color finalColor, float finalColorDuration)
        {
            float dur = 0;
            
            while (dur < blinkDuration)
            {
                dur += Time.deltaTime;

                Lighting2D.LightmapPresets[0].darknessColor = Color.Lerp(fromColor, blinkColor, Mathf.Clamp(dur / 1f, 0f, 1f));

                yield return null;
            }

            yield return new WaitForSeconds(blinkDuration);

            yield return StartCoroutine(SetDarknessColor(blinkColor, finalColor, finalColorDuration));
        }

        private IEnumerator SetDarknessColor(Color fromColor, Color newColor, float duration)
        {
            float dur = 0;
            
            while (dur < duration)
            {
                dur += Time.deltaTime;

                Lighting2D.LightmapPresets[0].darknessColor = Color.Lerp(fromColor, newColor, Mathf.Clamp(dur / duration, 0f, 1f));

                yield return null;
            }
        }

        private void OnEnvironmentStateChange(EnvironmentState state, EnvironmentState prevState)
        {
            foreach (Zombie zombie in Gamesystem.Instance.GameobjectHolder.zombies)
                zombie.OnEnvironmentStateChange(state, prevState);

            foreach (Player player in Gamesystem.Instance.GameobjectHolder.players)
                player.OnEnvironmentStateChange(state, prevState);

            foreach (Structure structure in Gamesystem.Instance.GameobjectHolder.structures.SelectMany(s => s.Value))
                structure.OnEnvironmentStateChange(state, prevState);

            foreach (var trap in Gamesystem.Instance.GameobjectHolder.traps)
                trap.OnEnvironmentStateChange(state, prevState);

            foreach (Entity entity in Gamesystem.Instance.GameobjectHolder.genericObjects.SelectMany(s => s.Value))
                entity.OnEnvironmentStateChange(state, prevState);
        }
        
        private void UpdateEnvironmentStateTexts()
        {
            Gamesystem.Instance.MapEditor.environmentStatusName.text = string.IsNullOrEmpty(displayEnvironmentStateName) ? "" : displayEnvironmentStateName;
            Gamesystem.Instance.MapEditor.environmentStatusCountdown.text = (displayEnvironmentStateCountdown > 0 && environmentState != EnvironmentState.Attack) ? displayEnvironmentStateCountdown.ToString() : "";
            Gamesystem.Instance.MapEditor.environmentStatusName.color = displayEnvironmentStateColor;
            Gamesystem.Instance.MapEditor.environmentStatusIcon.sprite = displayEnvironmentStateIcon;

            Gamesystem.Instance.MapEditor.environmentStatusIcon.enabled = displayEnvironmentStateIcon != null;

            displayEnvironmentStateCountdown--;
        }

        public bool CanSpawnNewMonsters()
        {
            return environmentState != EnvironmentState.Day;
        }
    }
}
