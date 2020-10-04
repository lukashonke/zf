using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Levels;
using Assets.Scenes.Scripts.Util;
using Michsky.UI.ModernUIPack;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scenes.Scripts.Mono
{
    //TODO munici do skladiste.. ale asi jako zasobniky
    // jako sloty - wood 1 slot, ammo 1/100 slotu

    public class Incomes
    {
        public string name;
        public int money;
    }

    public class AutosellInfo
    {
        public bool autosell;
        public AutosellPolicy policy;
    }

    public enum AutosellPolicy // on change change in occurences
    {
        SellAll,
        Keep5,
        Keep10,
        Keep100
    }

    public class Gamestatus : MonoBehaviour
    {
        public static Gamestatus Instance;

        public Dictionary<GameResource, int> resources = new Dictionary<GameResource, int>();
        public Dictionary<GameResource, GameObject> resourceObjects = new Dictionary<GameResource, GameObject>();
        public Dictionary<ZombieClass, GameObject> zombieStorageObjects = new Dictionary<ZombieClass, GameObject>();
        public Dictionary<GameResource, bool> resourceAutobuy = new Dictionary<GameResource, bool>();
        public Dictionary<GameResource, int> priceFor1ForBuying = new Dictionary<GameResource, int>();

        public Dictionary<(ZombieClass, ZombieCorpseDamage), AutosellInfo> zombieAutosell = new Dictionary<(ZombieClass, ZombieCorpseDamage), AutosellInfo>();
        public Dictionary<(ZombieClass, ZombieCorpseDamage), int> storedZombies = new Dictionary<(ZombieClass, ZombieCorpseDamage), int>();
        public Dictionary<(ZombieClass, ZombieCorpseDamage), int> zombieCorpseSellPrice = new Dictionary<(ZombieClass, ZombieCorpseDamage), int>();

        private Dictionary<(ZombieClass, ZombieCorpseDamage), TextMeshProUGUI> zombieCorpseDamageTexts = new Dictionary<(ZombieClass, ZombieCorpseDamage), TextMeshProUGUI>(); 
        private Dictionary<ZombieClass, TextMeshProUGUI> zombieCorpseTexts = new Dictionary<ZombieClass, TextMeshProUGUI>();
        private Dictionary<(ZombieClass, ZombieCorpseDamage), GameObject> policySelectors = new Dictionary<(ZombieClass, ZombieCorpseDamage), GameObject>(); 

        public TextMeshProUGUI moneyText;
        public TextMeshProUGUI balanceText;
        public TextMeshProUGUI zombieStatusText;

        public int zombieStatus;

        public List<Worker> freeWorkers = new List<Worker>();
        public List<Incomes> incomes = new List<Incomes>();

        void OnEnable()
        {
            Instance = this;

            foreach (GameResource o in Enum.GetValues(typeof(GameResource)))
            {
                resources.Add(o, 0);
                priceFor1ForBuying.Add(o, 1);
                resourceAutobuy.Add(o, true);
            }

            AddResource(10000, GameResource.Money, false);

            priceFor1ForBuying[GameResource.Wood] = 5;
            priceFor1ForBuying[GameResource.Stone] = 10;

            priceFor1ForBuying[GameResource.Arrow] = 1;
            priceFor1ForBuying[GameResource.PistolAmmo] = 2;
            priceFor1ForBuying[GameResource.RifleAmmo] = 4;
            priceFor1ForBuying[GameResource.ShotgunAmmo] = 3;

            foreach (ZombieClass zombieType in Enum.GetValues(typeof(ZombieClass)))
            {
                foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
                {
                    //if we filter it here it wont be in that mission

                    storedZombies.Add((zombieType, zombieCorpseDamage), 0);

                    zombieAutosell.Add((zombieType, zombieCorpseDamage), new AutosellInfo()
                    {
                        autosell = false,
                        policy = AutosellPolicy.SellAll
                    });

                    zombieCorpseSellPrice.Add((zombieType, zombieCorpseDamage), 0);
                }
            }

            zombieCorpseSellPrice[(ZombieClass.Infected, ZombieCorpseDamage.Undamaged)] = 10;
            zombieCorpseSellPrice[(ZombieClass.Infected, ZombieCorpseDamage.MinorDamage)] = 8;
            zombieCorpseSellPrice[(ZombieClass.Infected, ZombieCorpseDamage.MajorDamage)] = 5;

            zombieCorpseSellPrice[(ZombieClass.Possessed, ZombieCorpseDamage.Undamaged)] = 20;
            zombieCorpseSellPrice[(ZombieClass.Possessed, ZombieCorpseDamage.MinorDamage)] = 16;
            zombieCorpseSellPrice[(ZombieClass.Possessed, ZombieCorpseDamage.MajorDamage)] = 10;

            zombieCorpseSellPrice[(ZombieClass.Zombie, ZombieCorpseDamage.Undamaged)] = 100;
            zombieCorpseSellPrice[(ZombieClass.Zombie, ZombieCorpseDamage.MinorDamage)] = 90;
            zombieCorpseSellPrice[(ZombieClass.Zombie, ZombieCorpseDamage.MajorDamage)] = 50;
        }

        public void InitializeReferences()
        {
            resourceObjects.Clear();

            var resourcesGo = Gamesystem.Instance.MapEditor.resourcesPanelContent;
            foreach (KeyValuePair<GameResource, int> kp in resources)
            {
                resourceObjects.Add(kp.Key, resourcesGo.GetChildrenWithName($"Resource_{kp.Key.ToString()}")[0].gameObject);
            }

            zombieStorageObjects.Clear();

            var zombieStorageGo = Gamesystem.Instance.MapEditor.zombieStoragePanelContent;
            foreach (var kp in storedZombies.Select(s => s.Key.Item1).Distinct().ToArray())
            {
                zombieStorageObjects.Add(kp, zombieStorageGo.GetChildrenWithName($"Zombie_{kp.ToString()}")[0].gameObject);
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
                ratioText.text = $"sell value: {zombieCorpseSellPrice[(kp.Key, ZombieCorpseDamage.Undamaged)].ToString()}${Environment.NewLine}extraction: 0 essence";

                iconGo.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
                {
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
                            transform.gameObject.GetComponent<Toggle>().isOn = zombieAutosell[(kp.Key, zombieCorpseDamage)].autosell;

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
                                OnSellZombie(kp.Key, zombieCorpseDamage, 1);
                            });
                        }

                        if (transform.gameObject.name == "Sell10")
                        {
                            transform.gameObject.GetComponent<Button>().onClick.AddListener(() =>
                            {
                                OnSellZombie(kp.Key, zombieCorpseDamage, 10);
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
                                OnHorizontalSelectorEvent(kp.Key, zombieCorpseDamage, pick);
                            });

                            selector.index = (int) zombieAutosell[(kp.Key, zombieCorpseDamage)].policy;

                            policySelectors.Add((kp.Key, zombieCorpseDamage), transform.gameObject);

                            if (!zombieAutosell[(kp.Key, zombieCorpseDamage)].autosell)
                            {
                                transform.gameObject.SetActive(false);
                            }
                        }
                    }
                }
            }
        }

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
            zombieAutosell[(zombieClass, corpse)].policy = (AutosellPolicy) choice;
        }

        public void OnSellZombie(ZombieClass zombieClass, ZombieCorpseDamage corpse, int count)
        {
            var currentCount = storedZombies[(zombieClass, corpse)];

            if (currentCount >= count)
            {
                storedZombies[(zombieClass, corpse)] -= count;
            }

            //TODO remove from storage

            RemoveFromStorageBoxes(zombieClass, corpse, count);

            AddResource(GetZombieCorpseSellValue(zombieClass, corpse) * count, GameResource.Money, true, true);

            UpdateZombieStorageCount();
        }

        public int GetZombieCorpseSellValue(ZombieClass zombieClass, ZombieCorpseDamage corpse)
        {
            return zombieCorpseSellPrice[(zombieClass, corpse)];
        }

        public void ToggleAutobuyZombieCorpse(ZombieClass zombieClass, ZombieCorpseDamage corpse, bool val)
        {
            zombieAutosell[(zombieClass, corpse)].autosell = val;

            autosellStartTime = Time.time + autosellStartTimeSinceChange;
        }

        public void Start()
        {
            InitializeReferences();

            StartCoroutine(UpdateStatusTexts());
        }

        private void RemoveFromStorageBoxes(int price, GameResource resource)
        {
            if (resource == GameResource.Money) return;

            int toRemove = price;
            foreach (var storage in GameobjectSelector.Instance.storages)
            {
                toRemove -= storage.RemoveResourceFromStorage(resource, price);
                if (toRemove <= 0) break;
            }
        }

        private void RemoveFromStorageBoxes(ZombieClass zombieClass, ZombieCorpseDamage corpse, int count)
        {
            int toRemove = count;
            foreach (var storage in GameobjectSelector.Instance.storages)
            {
                toRemove -= storage.RemoveZombieCorpseFromStorage(zombieClass, corpse, count);
                if (toRemove <= 0) break;
            }
        }

        /// <summary>
        /// returns how much was NOT added
        /// </summary>
        private int AddResourceToStorage(int ammount, GameResource resource)
        {
            if (resource == GameResource.Money) return 0;

            int toAdd = ammount;
            foreach (var storage in GameobjectSelector.Instance.storages)
            {
                toAdd -= storage.AddResourceToStorage(resource, ammount);
                if (toAdd <= 0) break;
            }

            return toAdd;
        }

        public bool Buy(int price, bool force=false, GameResource resource=GameResource.Money)
        {
            if (force || HasResource(price))
            {
                RemoveFromStorageBoxes(price, resource);

                resources[resource] -= price;
                UpdateCurrentResources(false);

                Gamesystem.Instance.GamespaceCanvas.AddSpentResource(resource, -price);
                return true;
            }

            return false;
        }

        public void OnDay()
        {
            foreach (var income in incomes)
            {
                AddResource(income.money, GameResource.Money, false, true);
            }
            UpdateCurrentResources(false);
        }

        public bool HasResource(int ammount, GameResource resource=GameResource.Money)
        {
            if (resources[resource] >= ammount)
            {
                return true;
            }

            return false;
        }

        public void AddResource(int money, GameResource resource=GameResource.Money, bool updateResources=true, bool addToStorageBoxes=false)
        {
            var toAdd = money;
            if (addToStorageBoxes)
            {
                var notAdded = AddResourceToStorage(money, resource);
                toAdd = money - notAdded;
            }

            resources[resource] += toAdd;
            if (updateResources)
            {
                UpdateCurrentResources(false);
                Gamesystem.Instance.GamespaceCanvas.AddSpentResource(resource, toAdd);
            }
        }

        public void AddZombieCorpse(ZombieClass typ, ZombieCorpseDamage dmg, int count)
        {
            storedZombies[(typ, dmg)] += count;

            UpdateCurrentResources(false);
        }

        private float autosellStartTime;
        private float autosellStartTimeSinceChange = 15f;

        private void UpdateAutosellZombieCorpse(ZombieClass typ, ZombieCorpseDamage dmg)
        {
            var autosellSettings = zombieAutosell[(typ, dmg)];

            if (autosellSettings.autosell)
            {
                var countStoredZombies = storedZombies[(typ, dmg)];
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
                    OnSellZombie(typ, dmg, toSell);
                }
            }
        }

        public bool HasZombieCorpse(ZombieClass typ, ZombieCorpseDamage dmg, int count)
        {
            return storedZombies[(typ, dmg)] >= count;
        }

        public void RemoveZombieCorpse(ZombieClass typ, ZombieCorpseDamage dmg, int count)
        {
            storedZombies[(typ, dmg)] -= count;

            UpdateCurrentResources(false);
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
                Gamesystem.Instance.GamespaceCanvas.AddSpentResource(resource, -money);
            }
        }

        public int BuyAmmo(GameResource ammo, int maxRounds, out int price, GameResource buyWith=GameResource.Money)
        {
            var stocked = resources[ammo];

            if (stocked >= maxRounds)
            {
                RemoveResource(maxRounds, ammo, false, true);
                price = 0;
                return maxRounds;
            }
            else if(resourceAutobuy[ammo])
            {
                var toBuy = maxRounds - stocked;

                var pricePerRound = priceFor1ForBuying[ammo];

                price = toBuy * pricePerRound;

                int roundsBought;

                if (resources[buyWith] >= price)
                {
                    roundsBought = toBuy;
                }
                else
                {
                    roundsBought = resources[buyWith] / pricePerRound;
                }

                price = roundsBought * pricePerRound;
                this.resources[buyWith] -= price;

                RemoveFromStorageBoxes(price, buyWith);

                Gamesystem.Instance.GamespaceCanvas.AddSpentResource(buyWith, -price);

                return toBuy;
            }

            price = 0;
            return 0;
        }

        private void UpdateCurrentResources(bool updateRatios)
        {
            moneyText.text = $"{Utils.FormatMoney(resources[GameResource.Money])}$";

            foreach (var kp in resources)
            {
                foreach (Transform child in resourceObjects[kp.Key].transform)
                {
                    if (child.gameObject.name == "Value")
                    {
                        if (kp.Key == GameResource.Money)
                        {
                            child.gameObject.GetComponent<TextMeshProUGUI>().text = kp.Value.ToString() + $"$";
                        }
                        else
                        {
                            child.gameObject.GetComponent<TextMeshProUGUI>().text = kp.Value.ToString();
                        }
                    }
                    else if (updateRatios && child.gameObject.name == "Ratio")
                    {
                        child.gameObject.GetComponent<TextMeshProUGUI>().text = $"buy 10 for {(priceFor1ForBuying[kp.Key]*10)}";
                    }
                }
            }

            UpdateZombieStorageCount();
        }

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
               

                /*int balance = 0;

                balance += incomes.Select(i => i.money).Sum();
                balance -= Gamesystem.Instance.GameobjectSelector.players.Select(p => p.dailyWage).Sum();

                balanceText.text = $"{(balance > 0 ? "+" : "")}{Utils.FormatMoney(balance)}$/day";
                zombieStatusText.text = $"Unknown zombie status";*/

                yield return new WaitForSeconds(1f);
            }
        }

        public int GetBuyForMoneyRatio(string resource)
        {
            Enum.TryParse(resource, out GameResource val);

            return priceFor1ForBuying[val];
        }

        public void Buy10ResourceForMoney(string resource)
        {
            Enum.TryParse(resource, out GameResource val);

            BuyResourceForMoney(10, val);
        }

        public void Buy100ResourceForMoney(string resource)
        {
            Enum.TryParse(resource, out GameResource val);

            BuyResourceForMoney(100, val);
        }

        public void OnPistolAmmoAutobuy(bool b) => OnAutobuy(b, GameResource.PistolAmmo);
        public void OnRifleAmmoAutobuy(bool b) => OnAutobuy(b, GameResource.RifleAmmo);
        public void OnShotgunAmmoAutobuy(bool b) => OnAutobuy(b, GameResource.ShotgunAmmo);
        public void OnArrowAutobuy(bool b) => OnAutobuy(b, GameResource.Arrow);

        private void OnAutobuy(bool b, GameResource resource)
        {
            resourceAutobuy[resource] = b;
        }

        private void BuyResourceForMoney(int ammount, GameResource resource)
        {
            // first add to storage boxes if capacity allows
            var notAdded = AddResourceToStorage(ammount, resource);
            ammount -= notAdded;

            var price = ammount * GetBuyForMoneyRatio(resource.ToString());
            if (HasResource(price, GameResource.Money))
            {
                Buy(price, false, GameResource.Money);

                AddResource(ammount, resource, true);
            }
        }

        public void RefreshTrapWorkers()
        {
            if (freeWorkers.Any())
            {
                foreach (Worker freeWorker in freeWorkers)
                {
                    freeWorker.RefreshWork();
                }
            }
        }

        private GameObject openedZombieStorageItem;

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

            // TODO skryvat i horizontal picker kdyz neni autobusy oznacen
        }
    }
}
