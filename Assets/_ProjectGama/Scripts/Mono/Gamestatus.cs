using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Mono.Storages;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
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

        public Dictionary<Type, Upgrade> globalUpgrades = new Dictionary<Type, Upgrade>();

        public int activityPointsIncludingKilling;
        public int activityPointsNoKilling = 0;

        public int playerPopulation;
        public int populationLimit;

        public int initialPopulationLimitBoost = 20;

        public Dictionary<GameResource, ResourceMetadata> resourceMetadata = new Dictionary<GameResource, ResourceMetadata>();
        public Dictionary<(ZombieClass, ZombieCorpseDamage), ZombieCorpseMetadata> zombieCorpseMetadata = new Dictionary<(ZombieClass, ZombieCorpseDamage), ZombieCorpseMetadata>();
        
        public Dictionary<GameResource, int> resources = new Dictionary<GameResource, int>();
        public Dictionary<GameResource, int> resourceLimits = new Dictionary<GameResource, int>();
        public Dictionary<GameResource, GameObject> resourceObjects = new Dictionary<GameResource, GameObject>();
        public Dictionary<ZombieClass, GameObject> zombieStorageObjects = new Dictionary<ZombieClass, GameObject>();

        public Dictionary<(ZombieClass, ZombieCorpseDamage), int> storedZombies = new Dictionary<(ZombieClass, ZombieCorpseDamage), int>();

        private Dictionary<(ZombieClass, ZombieCorpseDamage), TextMeshProUGUI> zombieCorpseDamageTexts = new Dictionary<(ZombieClass, ZombieCorpseDamage), TextMeshProUGUI>(); 
        private Dictionary<ZombieClass, TextMeshProUGUI> zombieCorpseTexts = new Dictionary<ZombieClass, TextMeshProUGUI>();
        private Dictionary<(ZombieClass, ZombieCorpseDamage), GameObject> policySelectors = new Dictionary<(ZombieClass, ZombieCorpseDamage), GameObject>(); 

        public List<Incomes> incomes = new List<Incomes>();

        private GameObject openedZombieStorageItem;

        private float autosellStartTime;
        private float autosellStartTimeSinceChange = 10f;
        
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
                
                TradeItem tradeSettings = Gamesystem.Instance.tradeSettings.resources.FirstOrDefault(t => t.resource == o);
                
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

            resourceMetadata[GameResource.PiercingArrow].tradeSettings.priceFor1WhenBoughtForMoney = 1;
            resourceMetadata[GameResource.PiercingArrow].tradeSettings.slotTaken = 1;

            resourceMetadata[GameResource.PiercingStoneBullet].tradeSettings.priceFor1WhenBoughtForMoney = 2;
            resourceMetadata[GameResource.PiercingStoneBullet].tradeSettings.slotTaken = 1;

            resourceMetadata[GameResource.AdvancedBullet].tradeSettings.priceFor1WhenBoughtForMoney = 4;
            resourceMetadata[GameResource.AdvancedBullet].tradeSettings.slotTaken = 1;

            foreach (ZombieClass zombieType in Enum.GetValues(typeof(ZombieClass)))
            {
                foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
                {
                    //if we filter it here it wont be in that mission

                    storedZombies.Add((zombieType, zombieCorpseDamage), 0);

                    zombieCorpseMetadata.Add((zombieType, zombieCorpseDamage), new ZombieCorpseMetadata()
                    {
                        autosell = false,
                        policy = AutosellPolicy.SellAll,
                        corpseSellPrice = 0
                    });
                }
            }
            
            zombieCorpseMetadata[(ZombieClass.ZombieCrippled, ZombieCorpseDamage.Undamaged)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.ZombieCrippled, ZombieCorpseDamage.MinorDamage)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.ZombieCrippled, ZombieCorpseDamage.MajorDamage)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.ZombieCrippled, ZombieCorpseDamage.Undamaged)].extractEssenceAmount = 1;
            zombieCorpseMetadata[(ZombieClass.ZombieCrippled, ZombieCorpseDamage.MinorDamage)].extractEssenceAmount = 1;
            zombieCorpseMetadata[(ZombieClass.ZombieCrippled, ZombieCorpseDamage.MajorDamage)].extractEssenceAmount = 1;
            
            zombieCorpseMetadata[(ZombieClass.ZombieWeak, ZombieCorpseDamage.Undamaged)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.ZombieWeak, ZombieCorpseDamage.MinorDamage)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.ZombieWeak, ZombieCorpseDamage.MajorDamage)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.ZombieWeak, ZombieCorpseDamage.Undamaged)].extractEssenceAmount = 1;
            zombieCorpseMetadata[(ZombieClass.ZombieWeak, ZombieCorpseDamage.MinorDamage)].extractEssenceAmount = 1;
            zombieCorpseMetadata[(ZombieClass.ZombieWeak, ZombieCorpseDamage.MajorDamage)].extractEssenceAmount = 1;
            
            zombieCorpseMetadata[(ZombieClass.Zombie, ZombieCorpseDamage.Undamaged)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.Zombie, ZombieCorpseDamage.MinorDamage)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.Zombie, ZombieCorpseDamage.MajorDamage)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.Zombie, ZombieCorpseDamage.Undamaged)].extractEssenceAmount = 1;
            zombieCorpseMetadata[(ZombieClass.Zombie, ZombieCorpseDamage.MinorDamage)].extractEssenceAmount = 1;
            zombieCorpseMetadata[(ZombieClass.Zombie, ZombieCorpseDamage.MajorDamage)].extractEssenceAmount = 1;

            zombieCorpseMetadata[(ZombieClass.ZombieEnhanced, ZombieCorpseDamage.Undamaged)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.ZombieEnhanced, ZombieCorpseDamage.MinorDamage)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.ZombieEnhanced, ZombieCorpseDamage.MajorDamage)].corpseSellPrice = 10;
            zombieCorpseMetadata[(ZombieClass.ZombieEnhanced, ZombieCorpseDamage.Undamaged)].extractEssenceAmount = 1;
            zombieCorpseMetadata[(ZombieClass.ZombieEnhanced, ZombieCorpseDamage.MinorDamage)].extractEssenceAmount = 1;
            zombieCorpseMetadata[(ZombieClass.ZombieEnhanced, ZombieCorpseDamage.MajorDamage)].extractEssenceAmount = 1;

            zombieCorpseMetadata[(ZombieClass.Werewolf, ZombieCorpseDamage.Undamaged)].corpseSellPrice = 1000;
            zombieCorpseMetadata[(ZombieClass.Werewolf, ZombieCorpseDamage.MinorDamage)].corpseSellPrice = 1000;
            zombieCorpseMetadata[(ZombieClass.Werewolf, ZombieCorpseDamage.MajorDamage)].corpseSellPrice = 1000;
            zombieCorpseMetadata[(ZombieClass.Werewolf, ZombieCorpseDamage.Undamaged)].extractEssenceAmount = 1000;
            zombieCorpseMetadata[(ZombieClass.Werewolf, ZombieCorpseDamage.MinorDamage)].extractEssenceAmount = 900;
            zombieCorpseMetadata[(ZombieClass.Werewolf, ZombieCorpseDamage.MajorDamage)].extractEssenceAmount = 500;

            zombieCorpseMetadata[(ZombieClass.Skeleton, ZombieCorpseDamage.Undamaged)].corpseSellPrice = 500;
            zombieCorpseMetadata[(ZombieClass.Skeleton, ZombieCorpseDamage.MinorDamage)].corpseSellPrice = 500;
            zombieCorpseMetadata[(ZombieClass.Skeleton, ZombieCorpseDamage.MajorDamage)].corpseSellPrice = 500;
            zombieCorpseMetadata[(ZombieClass.Skeleton, ZombieCorpseDamage.Undamaged)].extractEssenceAmount = 500;
            zombieCorpseMetadata[(ZombieClass.Skeleton, ZombieCorpseDamage.MinorDamage)].extractEssenceAmount = 450;
            zombieCorpseMetadata[(ZombieClass.Skeleton, ZombieCorpseDamage.MajorDamage)].extractEssenceAmount = 250;
        }

        public void Start()
        {
            InitializeReferences();

            StartCoroutine(UpdateStatusTexts());

            OnOvenChange();
        }

        public void InitializeReferences()
        {
            zombieCorpseTexts.Clear();
            zombieCorpseDamageTexts.Clear();
            zombieCorpseDamageTexts.Clear();
            resourceObjects.Clear();
            policySelectors.Clear();

            var resourcesGo = Gamesystem.Instance.MapEditor.resourcesPanelContent;
            foreach (KeyValuePair<GameResource, int> kp in resources)
            {
                var child = resourcesGo.GetChildrenWithName($"Resource_{kp.Key.ToString()}");

                if (child != null && child.Length > 0)
                {
                    resourceObjects.Add(kp.Key, child[0].gameObject);
                }
            }

            zombieStorageObjects.Clear();

            var zombieStorageGo = Gamesystem.Instance.MapEditor.zombieStoragePanelContent;
            foreach (var kp in storedZombies.Select(s => s.Key.Item1).Distinct().ToArray())
            {
                var uiObject = zombieStorageGo.GetChildrenWithName($"Zombie_{kp.ToString()}");

                if (uiObject.Length > 0)
                {
                    zombieStorageObjects.Add(kp, zombieStorageGo.GetChildrenWithName($"Zombie_{kp.ToString()}")[0].gameObject);
                }
            }

            foreach (var kp in zombieStorageObjects)
            {
                var go = kp.Value;

                // collapse
                var rect2 = go.GetComponent<RectTransform>();
                rect2.sizeDelta = new Vector2(rect2.sizeDelta.x, 80);

                zombieCorpseTexts.Add(kp.Key, go.GetChildrenWithName("Value")[0].gameObject.GetComponent<TextMeshProUGUI>());

                var iconGo = go.GetChildrenWithName("UncollapseIcon")[0].gameObject;

                var ratioText = go.GetChildrenWithName("Ratio")[0].gameObject.GetComponent<TextMeshProUGUI>();
                ratioText.text = $"sell value: {zombieCorpseMetadata[(kp.Key, ZombieCorpseDamage.Undamaged)].corpseSellPrice.ToString()}${Environment.NewLine}extraction: 0 essence";

                iconGo.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
                {
                    MasterAudio.PlaySoundAndForget(Gamesystem.References.categoryCollapseSoundEffect);

                    OnZombieStorageItemCollapse(go);
                });

                var hiddenControlsGo = go.GetChildrenWithName("HiddenControls")[0].gameObject;

                hiddenControlsGo.SetActive(false);
                foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
                {
                    zombieCorpseDamageTexts.Add((kp.Key, zombieCorpseDamage), go.GetChildByNameRecursively($"{zombieCorpseDamage.ToString()}Count").GetComponent<TextMeshProUGUI>());

                    var corpseDamagePanel = hiddenControlsGo.transform.Find($"{zombieCorpseDamage.ToString()}Group");

                    foreach (Transform transform in corpseDamagePanel.transform)
                    {
                        if (transform.gameObject.name == "AutosellToggle")
                        {
                            transform.gameObject.GetComponent<Toggle>().isOn = zombieCorpseMetadata[(kp.Key, zombieCorpseDamage)].autosell;

                            transform.gameObject.GetComponent<Toggle>().onValueChanged.AddListener(val =>
                            {
                                ToggleAutobuyZombieCorpse(kp.Key, zombieCorpseDamage, val);

                                policySelectors[(kp.Key, zombieCorpseDamage)].SetActive(val);
                            });
                        }

                        if (transform.gameObject.name == "Sell1")
                        {
                            transform.gameObject.GetComponent<Button>().onClick.AddListener(() =>
                            {
                                MasterAudio.PlaySoundAndForget(Gamesystem.References.onSellZombieSoundEffect);

                                SellZombie(kp.Key, zombieCorpseDamage, 1, true);
                            });
                        }

                        if (transform.gameObject.name == "Sell10")
                        {
                            transform.gameObject.GetComponent<Button>().onClick.AddListener(() =>
                            {
                                MasterAudio.PlaySoundAndForget(Gamesystem.References.onSellZombieSoundEffect);

                                SellZombie(kp.Key, zombieCorpseDamage, 10, true);
                            });
                        }

                        if (transform.gameObject.name == "PolicySelector")
                        {
                            var selector = transform.gameObject.GetComponent<HorizontalSelector>();
                            selector.itemList.Clear();

                            foreach (AutosellPolicy policy in Enum.GetValues(typeof(AutosellPolicy)))
                            {
                                string toCreateLabel = "";
                                switch (policy)
                                {
                                    case AutosellPolicy.SellAll:
                                        toCreateLabel = "Sell all";
                                        break;
                                    case AutosellPolicy.Keep5:
                                        toCreateLabel = "Keep 5 for extraction";
                                        break;
                                    case AutosellPolicy.Keep10:
                                        toCreateLabel = "Keep 10 for extraction";
                                        break;
                                    case AutosellPolicy.Keep100:
                                        toCreateLabel = "Keep 100 for extraction";
                                        break;
                                    default:
                                        throw new ArgumentOutOfRangeException();
                                }

                                selector.CreateNewItem(toCreateLabel);
                            }

                            selector.selectorEvent.AddListener(pick =>
                            {
                                MasterAudio.PlaySoundAndForget(Gamesystem.References.uiClickSoundEffect);

                                OnHorizontalSelectorEvent(kp.Key, zombieCorpseDamage, pick);
                            });

                            selector.index = (int) zombieCorpseMetadata[(kp.Key, zombieCorpseDamage)].policy;

                            policySelectors.Add((kp.Key, zombieCorpseDamage), transform.gameObject);

                            if (!zombieCorpseMetadata[(kp.Key, zombieCorpseDamage)].autosell)
                            {
                                transform.gameObject.SetActive(false);
                            }
                        }
                    }
                }
            }

            foreach (var resourceSettings in Gamesystem.Instance.tradeSettings.resources)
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
                    foreach (var resourceSettings in Gamesystem.Instance.tradeSettings.resources)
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

        /// <summary>
        /// updates UI labels about zombie corpses stored in storage
        /// </summary>
        private void UpdateZombieStorageCount()
        {
            foreach (var kp in zombieCorpseTexts)
            {
                int sum = 0;

                foreach (var storedKp in zombieCorpseDamageTexts)
                {
                    var countOfThisCorpseType = storedZombies[storedKp.Key];
                    sum += countOfThisCorpseType;

                    zombieCorpseDamageTexts[storedKp.Key].text = countOfThisCorpseType.ToString();
                }

                kp.Value.text = sum.ToString();
            }
        }

        public void OnHorizontalSelectorEvent(ZombieClass zombieClass, ZombieCorpseDamage corpse, int choice)
        {
            zombieCorpseMetadata[(zombieClass, corpse)].policy = (AutosellPolicy) choice;
        }

        /// <summary>
        /// takes a zombie corpse and deletes it. Receives money. 
        /// </summary>
        public void SellZombie(ZombieClass zombieClass, ZombieCorpseDamage corpse, int count, bool removeFromStorage)
        {
            if (removeFromStorage)
            {
                var currentCount = storedZombies[(zombieClass, corpse)];

                if (currentCount >= count)
                {
                    storedZombies[(zombieClass, corpse)] -= count;
                }

                //TODO remove from storage

                RemoveFromStorageBoxes(zombieClass, corpse, count);
            }

            AddResource(GetZombieCorpseSellValue(zombieClass, corpse) * count, GameResource.Money, true, true);

            if (removeFromStorage)
            {
                UpdateZombieStorageCount();
            }
        }

        public int GetZombieCorpseSellValue(ZombieClass zombieClass, ZombieCorpseDamage corpse)
        {
            return zombieCorpseMetadata[(zombieClass, corpse)].corpseSellPrice;
        }

        public void ToggleAutobuyZombieCorpse(ZombieClass zombieClass, ZombieCorpseDamage corpse, bool val)
        {
            zombieCorpseMetadata[(zombieClass, corpse)].autosell = val;

            autosellStartTime = Time.time + autosellStartTimeSinceChange;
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

        private void RemoveFromStorageBoxes(ZombieClass zombieClass, ZombieCorpseDamage corpse, int count)
        {
            int toRemove = count;
            foreach (var storage in GameobjectHolder.Instance.storages.Where(r => r.ResourcesStoredCountToGlobalResources()))
            {
                toRemove -= storage.RemoveZombieCorpseFromStorage(zombieClass, corpse, count);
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
            var limit = resourceLimits[resourceToAdd];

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

        public void AddZombieCorpse(ZombieClass zombieClass, ZombieCorpseDamage zombieCorpseDamageType, int count)
        {
            storedZombies[(zombieClass, zombieCorpseDamageType)] += count;

            UpdateCurrentResources(false);
        }

        public bool HasZombieCorpse(ZombieClass zombieClass, ZombieCorpseDamage zombieCorpseDamageType, int count)
        {
            return storedZombies[(zombieClass, zombieCorpseDamageType)] >= count;
        }

        public void RemoveZombieCorpse(ZombieClass zombieClass, ZombieCorpseDamage zombieCorpseDamageType, int count)
        {
            storedZombies[(zombieClass, zombieCorpseDamageType)] -= count;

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

        private void UpdateAutosellZombieCorpse(ZombieClass zombieClass, ZombieCorpseDamage zombieCorpseDamageType)
        {
            var autosellSettings = zombieCorpseMetadata[(zombieClass, zombieCorpseDamageType)];

            if (autosellSettings.autosell)
            {
                var countStoredZombies = storedZombies[(zombieClass, zombieCorpseDamageType)];
                int toKeep = 0;
                switch (autosellSettings.policy)
                {
                    case AutosellPolicy.SellAll:
                        toKeep = 0;
                        break;
                    case AutosellPolicy.Keep5:
                        toKeep = 5;
                        break;
                    case AutosellPolicy.Keep10:
                        toKeep = 10;
                        break;
                    case AutosellPolicy.Keep100:
                        toKeep = 100;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                int toSell = countStoredZombies <= toKeep ? 0 : countStoredZombies - toKeep;
                if (toSell > 0)
                {
                    SellZombie(zombieClass, zombieCorpseDamageType, toSell, true);
                }
            }
        }

        private void UpdateCurrentResources(bool updateRatios)
        {
            //moneyText.text = $"{Utils.FormatMoney(resources[GameResource.Money])}g";
            Gamesystem.Instance.MapEditor.zombieStatusText.text = $"{activityPointsNoKilling} AP";

            if (playerPopulation > populationLimit)
            {
                Gamesystem.Instance.MapEditor.populationText.color = Color.red;
                Gamesystem.Instance.MapEditor.populationText.text = $"{playerPopulation}/{populationLimit}";
            }
            else
            {
                Gamesystem.Instance.MapEditor.populationText.color = Color.white;
                Gamesystem.Instance.MapEditor.populationText.text = $"{playerPopulation}/{populationLimit}";
            }

            foreach (var kp in resources)
            {
                TradeItem tradeSettings = Gamesystem.Instance.tradeSettings.resources.FirstOrDefault(t => t.resource == kp.Key);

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
                var limit = resourceLimits[kp.Key];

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

            UpdateZombieStorageCount();
        }

        public int GetFreeCapacityForResource(GameResource resource)
        {
            if (resourceLimits[resource] <= 0) return int.MaxValue;
            
            return resourceLimits[resource] - resources[resource];
        }

        private readonly WaitForSeconds updateStatusTextWait = new WaitForSeconds(1f);

        public IEnumerator UpdateStatusTexts()
        {
            UpdateCurrentResources(true);
            while (true)
            {
                UpdateCurrentResources(false);

                if (autosellStartTime < Time.time)
                {
                    foreach (var kp in storedZombies.Keys.ToList())
                    {
                        UpdateAutosellZombieCorpse(kp.Item1, kp.Item2);
                    }

                    autosellStartTime = Time.time + 5f;
                }

                yield return updateStatusTextWait;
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

        public void OnPistolAmmoAutobuy(bool b) => OnAutobuy(b, GameResource.PiercingStoneBullet);
        public void OnRifleAmmoAutobuy(bool b) => OnAutobuy(b, GameResource.AdvancedBullet);
        public void OnArrowAutobuy(bool b) => OnAutobuy(b, GameResource.PiercingArrow);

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

        public Bed FindFreeBed()
        {
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(Bed)))
            {
                return (Bed) GameobjectHolder.Instance.structures[typeof(Bed)].FirstOrDefault(b => b != null && b is Bed bed && bed.isAlive && bed.assignedPlayers.Count < bed.maxPlayers);
            }

            return null;
        }

        public void OnPlayersChange()
        {
            playerPopulation = GameobjectHolder.Instance.players.Count(p => p != null && p.isAlive);

            UpdatePopulationInfo();
        }

        public int GetResourceStorageCapacity()
        {
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(LargeStorageBox)))
            {
                return GameobjectHolder.Instance.structures[typeof(LargeStorageBox)].Sum(s => ((LargeStorageBox) s).capacity);
            }
            
            return 0;
        }

        private void UpdatePopulationInfo()
        {
            //TODO
            
            // show notification about missing beds only if player has Barracks
            /*if (GameobjectHolder.Instance.rooms.Any(r => r.GetRoomType() == RoomType.HeroLounge))
            {
                int notificationId = "player-population-nobeds".GetHashCode();
                if (playerPopulation > populationLimit)
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, notificationId, $"Population limit exceeded!", "TODO", float.MaxValue, Gamesystem.References.genericIcon);
                }
                else
                {
                    Gamesystem.Instance.NotificationSystem.RemoveNotification(notificationId);
                }
            }*/
        }

        public void OnBedsChange()
        {
            /*if (GameobjectHolder.Instance.structures.ContainsKey(typeof(Bed)))
            {
                populationLimit = GameobjectHolder.Instance.structures[typeof(Bed)].Where(b => b != null && b.isAlive).Sum(b => ((Bed)b).maxPlayers) + initialPopulationLimitBoost;
            }*/

            foreach (Player player in GameobjectHolder.Instance.players.Where(p => p.assignedBed == null))
            {
                if (player.usesBed)
                {
                    player.TryToFindBed();
                }
            }
        }

        public void OnCropFieldChange()
        {
            /*if (GameobjectHolder.Instance.structures.ContainsKey(typeof(CropField)))
            {
                populationLimit = GameobjectHolder.Instance.structures[typeof(CropField)].Where(b => b != null && b.isAlive).Sum(c => ((CropField)c).GeneratePopulationPoints()) + initialPopulationLimitBoost;
            }

            UpdatePopulationInfo();*/
        }

        public void OnOvenChange()
        {
            if (GameobjectHolder.Instance.structures.ContainsKey(typeof(Oven)))
            {
                populationLimit = GameobjectHolder.Instance.structures[typeof(Oven)].Where(b => b != null && b.isAlive).Sum(c => ((Oven)c).GeneratePopulationPoints()) + initialPopulationLimitBoost;
            }
            else
            {
                populationLimit = initialPopulationLimitBoost;
            }

            UpdatePopulationInfo();
        }

        public int GetFreePopulationLimit()
        {
            return populationLimit - playerPopulation;
        }

        public void AddGlobalUpgrade(Upgrade upgrade, bool apply=true)
        {
            globalUpgrades.Add(upgrade.GetType(), upgrade);

            if (apply)
            {
                foreach (Entity entity in GameobjectHolder.Instance.references.Values)
                {
                    ApplyGlobalUpgrade(entity, upgrade);
                }
            }
        }

        public bool CanAddGlobalUpgrade(Upgrade upgrade)
        {
            return !globalUpgrades.ContainsKey(upgrade.GetType());
        }

        public void OnSpawn(Entity e)
        {
            if (e == null || !e.CanReceiveGlobalUpgrade()) return;
            
            foreach (Upgrade upgrade in globalUpgrades.Values)
            {
                ApplyGlobalUpgrade(e, upgrade);
            }
        }

        public void ApplyGlobalUpgrade(Entity e, Upgrade upgrade)
        {
            e.BuyAndApplyUpgrade(upgrade, false);
        }
    }
}
