using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Util;
using FoW;
using Michsky.UI.ModernUIPack;
using Newtonsoft.Json;
using Pathfinding;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono.Entities
{
    /// <summary>
    /// base game's object. Can be zombie, soldier, wall, door, projectile, etc. 
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Entity : SerializedMonoBehaviour
    {
        [FoldoutGroup("References")] public GameObject parentEntity;
        [HideInInspector][FoldoutGroup("References")] public Rigidbody2D rb;
        [HideInInspector][FoldoutGroup("References")] public Collider2D triggerCollider; // if entity has a trigger collider, its here. Otherwise any other collider is here
        [HideInInspector][FoldoutGroup("References")] public Collider2D physicsCollider; // if entity has a non-Trigger collider, its here. Otherwise any collider is here.
        [HideInInspector][FoldoutGroup("References")] public FogOfWarEvents fowEvents; // fog of war event subscriber

        [HideInInspector][FoldoutGroup("References")] public Healthbar healthbar; // TODO healthbar should be replaced by more generic statusbar
        [HideInInspector][FoldoutGroup("References")] public Statusbar statusbar;
        [HideInInspector][FoldoutGroup("References")] protected GameObject selectedIndicator;

        [JsonProperty][FoldoutGroup("Object")] [Tooltip("Required for save / load functionality. The enum is there only to reserve 'unique IDs' for prefabs. ")]
        public PrefabIds prefabId;
        [FoldoutGroup("Object")][Tooltip("ID of the living entity")]
        public long entityId;

        [HideInInspector][Tooltip("If true, this is not a real living object, but only a half faded out 'placeholder' that the player is currently building")]
        public bool isBuildingPlaceholder = false;
        [JsonProperty][HideInInspector][Tooltip("If true, this entity is registered in the GameobjectHolder and its reference is stored and accessable.")]
        public bool isRegistered = false;

        [JsonProperty][FoldoutGroup("Main")][Tooltip("Whether this entity is in the zombie team or in the player's team. Affects who this entity attacks.")]
        public Team team;

        /// <summary>
        /// relative size of this entity. 
        /// Default is 1. 
        /// If bigger, it is easier to be hit by projectiles, if smaller, it is more difficult.
        /// </summary>
        [JsonProperty][FoldoutGroup("Main")][Tooltip("Default 1. Affects accuracy of projectiles, etc. Bigger entities are easier to hit. Smaller are more difficult to hit.")]
        public float physicalSize = 1;

        [JsonProperty][FoldoutGroup("Health")][HorizontalGroup("Health/Hp")][MinValue(0)][MaxValue("maxHp")][Tooltip("How much health points does the entity currently have")]
        public int hp;
        [JsonProperty][FoldoutGroup("Health")][HorizontalGroup("Health/Hp")][MinValue(0)][MaxValue(1000000)][Tooltip("Max number of health points")]
        public int maxHp;
        [JsonProperty][FoldoutGroup("Health")][ReadOnly][Tooltip("Specifies if entity is alive or dead.")]
        public bool isAlive;

        #if UNITY_EDITOR
        [FoldoutGroup("AI")][Tooltip("List of entities that currently have this entity as attack target.")]
        public List<Entity> attackers = new List<Entity>(); // list is visible in Unity Editor
        #else
        public HashSet<Entity> attackers = new HashSet<Entity>(); // use more performant hashset on production build
        #endif

        [StoreEntityReferenceUsing(nameof(carriedById))][FoldoutGroup("Main")][Tooltip("Who is currently carrying this entity")]
        public Entity carriedBy = null;
        [JsonProperty][HideInInspector] 
        public long carriedById;

        [FoldoutGroup("Main")][Tooltip("Is this entity visible in fog of war?")]
        public bool currentlyVisibleDueToFow;

        [FoldoutGroup("Main")][Tooltip("Point towards which this entity is ALWAYS rotated (including when moving). Used eg. when shooting at a target.")]
        public Vector3? rotationTarget;

        [FoldoutGroup("Main")][Tooltip("Points towards which this entity is rotated ONLY if it has nothing to do.")]
        public IdleRotationTarget? idleRotationTarget;

        /// <summary>
        /// saved material of this entity
        /// </summary>
        protected Material defaultMaterial;

        protected bool affectedCoroutineCheckActive = false;
        protected float affectedValidityCheckInterval = .5f;

        private bool isSelected;

        public Entity()
        {
            
        }

        public virtual void Awake()
        {
            /*if (!isPlaceholder)
            {
                if (entityId == 0) // musi byt podminka pro restornuti nahrané hry
                {
                    entityId = Gamesystem.GetNextEntityId();
                }
            }*/

            var renderer = GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                this.defaultMaterial = renderer.material;
            }

            // this is required for objects that were created by the Scene editor
            if (!isRegistered && CanRegisterObject())
            {
                RegisterObject(null);
                isRegistered = true;
            }

            rb = GetComponent<Rigidbody2D>();

            triggerCollider = GetComponents<Collider2D>().FirstOrDefault(t => t.isTrigger);
            if (triggerCollider == null)
            {
                triggerCollider = GetComponent<Collider2D>();
            }

            physicsCollider = GetComponents<Collider2D>().FirstOrDefault(t => !t.isTrigger);
            if (physicsCollider == null)
            {
                physicsCollider = GetComponent<Collider2D>();
            }

            selectedIndicator = this.gameObject.GetChildrenWithName("SelectedIndicator").FirstOrDefault()?.gameObject;

            if (selectedIndicator != null)
            {
                selectedIndicator.SetActive(false);
            }
        }

        // Start is called before the first frame update
        public virtual void Start()
        {
            if(maxHp == 0 && hp > 0) Debug.LogWarning($"Entity {this} has zero maxhp. Needs to be corrected");

            isAlive = hp > 0;

            healthbar = this.gameObject.GetComponent<Healthbar>();
            if (healthbar != null)
            {
                healthbar.SetMaxHp(maxHp);
                healthbar.SetHp(hp);
            }

            statusbar = this.gameObject.GetComponent<Statusbar>();

            fowEvents = this.gameObject.GetComponent<FogOfWarEvents>();

            //if (isPlaceholder)
            {
                if (Gamesystem.Instance.DayNightManager.isNight)
                {
                    OnNight();
                }
                else
                {
                    OnDay();
                }
            }

            if (!isAlive)
            {
                OnDie(null);
            }
        }

        public virtual void FixedUpdate()
        {
            if (this.carriedBy != null)
            {
                this.transform.position = carriedBy.GetCarryPoint();
            }
        }

        // Update is called once per frame
        public virtual void Update()
        {
            //Debug.DrawLine(this.transform.position, this.transform.position + GetForwardVector(), Color.red, 1f);
        }

        public virtual Vector3 GetPosition()
        {
            if (rb != null) return this.rb.position;

            try
            {
                return this.transform.position;
            }
            catch (Exception)
            {
                // happens sometimes for 1 frame when object forcefully deleted
                return Vector3.zero;
            }
        }

        public virtual bool HasBoundsBox()
        {
            return false;
        }

        public virtual Bounds GetBoundsBox()
        {
            return default(Bounds);
        }

        /// <summary>
        /// Gets closes points from the 'from' position to the collider of this object.
        /// In other words, returns nearest edge point of this object.
        /// </summary>
        public Vector3 GetBoundsPosition(Vector2 from, bool extendedCollider=false)
        {
            if (triggerCollider == null) return GetPosition();

            if (extendedCollider && HasBoundsBox())
            {
                return GetBoundsBox().ClosestPoint(from);
            }
            else
            {
                return triggerCollider.ClosestPoint(from);
            }
        }

        public virtual void OnCollisionEnter2D(Collision2D collision)
        {

        }

        public virtual void OnCollisionExit2D(Collision2D collision)
        {

        }

        public virtual void OnCollisionStay2D(Collision2D collision)
        {

        }

        public virtual void OnTriggerEnter2D(Collider2D collider)
        {

        }

        public virtual void OnTriggerExit2D(Collider2D collision)
        {

        }

        public virtual void OnTriggerStay2D(Collider2D collision)
        {

        }

        public virtual void OnKill(Entity target)
        {

        }

        public virtual void ReceiveDamage(int damage, Entity dealer)
        {
            if (isAlive)
            {
                hp -= damage;

                if (healthbar != null)
                {
                    healthbar.SetHp(hp);
                }

                if (hp <= 0)
                {
                    isAlive = false;

                    if (dealer != null)
                    {
                        dealer.OnKill(this);
                    }

                    OnDie(dealer);
                }
            }
        }

        public virtual void OnDie(Entity killer)
        {
            if (statusbar != null)
            {
                statusbar.HideAll();
            }
        }

        public Vector3 GetForwardVector()
        {
            return Utils.GetHeading(this.transform);
        }

        public Vector3 GetForwardVector(float angle)
        {
            if (angle == 0)
                return GetForwardVector();

            return Quaternion.Euler(new Vector3(0, 0, angle)) * GetForwardVector();
        }

        public void SetRotation(Quaternion newRot)
        {
            this.rb.transform.rotation = newRot;
        }

        public virtual bool IsFriendly(Entity target)
        {
            if (target is NaturalObject) return true;

            return this.team == target.team;
        }

        public virtual Bounds GetPathfindingBounds()
        {
            var xpos = this.GetPosition();
            var bounds = new Bounds(xpos, new Vector3(this.transform.localScale.x, this.transform.localScale.y));

            return bounds;
        }

        public virtual void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            AstarPath.active.UpdateGraphs(bounds);
            //AstarPath.active.FlushGraphUpdates();
        }

        public void SetRotationTarget(Vector3? position)
        {
            rotationTarget = position;
        }

        public void Clear()
        {
            StopAllCoroutines();
        }

        public virtual IEnumerable<DropdownItem> GetDropdownItems(int dropdownIndex)
        {
            return null;
        }

        public virtual string GetDropdownLabel(int dropdownIndex)
        {
            return "";
        }

        protected virtual void OnDropdownChangeIndex(int dropdownIndex, int index)
        {
            var items = GetDropdownItems(dropdownIndex).ToList();
            OnDropdownChange(dropdownIndex, items[index]);
        }

        public virtual void OnDropdownChange(int dropdownIndex, DropdownItem item)
        {
            
        }

        private void SetupDropdown(GameObject infoPanel, int dropdownIndex)
        {
            // ---- first dropdown (worker role)
            var dropdownItems = GetDropdownItems(dropdownIndex);
            var dropdownGo1 = infoPanel.GetChildByNameRecursively("ItemDropdown" + dropdownIndex);
            if (dropdownItems != null)
            {
                infoPanel.GetChildByNameRecursively($"ItemDropdown{dropdownIndex}Label").GetComponent<TextMeshProUGUI>().text = GetDropdownLabel(dropdownIndex);

                dropdownGo1.SetActive(true);

                var dropdown1 = dropdownGo1.GetChildrenWithName("Dropdown")[0].GetComponent<CustomDropdown>();

                dropdown1.selectedItemIndex = 0;

                dropdown1.dropdownItems = new List<CustomDropdown.Item>();

                int index = 0;
                foreach (DropdownItem dropdownItem in dropdownItems)
                {
                    dropdown1.CreateNewItem(dropdownItem.name, dropdownItem.icon ?? Gamesystem.Instance.genericIcon);
                    if (dropdownItem.selected)
                    {
                        dropdown1.selectedItemIndex = index;
                    }
                    index++;
                }

                dropdown1.dropdownEvent.RemoveAllListeners();
                dropdown1.dropdownEvent.AddListener(itemIndex =>
                {
                    OnDropdownChangeIndex(dropdownIndex, itemIndex);
                    FillEntityInfoTab(infoPanel);
                });
                dropdown1.SetupDropdown();
            }
            else
            {
                dropdownGo1.SetActive(false);
            }
        }

        public virtual void FillEntityInfoTab(GameObject infoPanel)
        {
            if (GetInfoPanelTitle() != null)
            {
                infoPanel.GetChildByNameRecursively("ItemTitle").GetComponent<TextMeshProUGUI>().text = GetInfoPanelTitle();
            }
            else
            {
                infoPanel.GetChildByNameRecursively("ItemTitle").GetComponent<TextMeshProUGUI>().text = "Info";
            }

            if (GetInfoPanelBriefDescription() != null)
            {
                infoPanel.GetChildByNameRecursively("ItemBriefDescription").GetComponent<TextMeshProUGUI>().text = GetInfoPanelBriefDescription();
            }
            else
            {
                infoPanel.GetChildByNameRecursively("ItemBriefDescription").GetComponent<TextMeshProUGUI>().text = "";
            }

            if (GetAdminInfoPanel().Any())
            {
                infoPanel.GetChildByNameRecursively("ItemAdminDescription").SetActive(true);
                infoPanel.GetChildByNameRecursively("ItemAdminDescription").GetComponent<TextMeshProUGUI>().text = string.Join(";", GetAdminInfoPanel());
            }
            else
            {
                infoPanel.GetChildByNameRecursively("ItemAdminDescription").SetActive(false);
            }

            SetupDropdown(infoPanel, 1);
            SetupDropdown(infoPanel, 2);

            var panelGo = infoPanel.GetChildByNameRecursively("ItemUpgradesPanel");

            /*var layout = panelGo.GetComponent<VerticalLayoutGroup>();
            layout.enabled = false;

            var fitter = panelGo.GetComponent<ContentSizeFitter>();
            fitter.enabled = false;*/

            foreach (Transform child in panelGo.transform)
            {
                if(child.gameObject != Gamesystem.Instance.MapEditor.entityClickUpgradeTemplate && child.gameObject.name != "ItemAdminDescription") GameObject.Destroy(child.gameObject);
            }

            if (GetAvailableUpgrades() != null && this is Character ch)
            {
                foreach (var upgrade in CharUtils.GetAvailableUpgrades(this, GetAvailableUpgrades()))
                {
                    var actionRow = Instantiate(Gamesystem.Instance.MapEditor.entityClickUpgradeTemplate, panelGo.transform);

                    var name = actionRow.GetChildrenWithName("Name").First();
                    var description = actionRow.GetChildrenWithName("Description").First();
                    var buyButton = actionRow.GetChildByNameRecursively("BuyButton");

                    var costs = upgrade.GetResourceCost();
                    int index = 0;
                    foreach (ItemCost cost in costs)
                    {
                        var costGo = actionRow.GetChildByNameRecursively($"CostItem{++index}");

                        if (costGo != null)
                        {
                            costGo.GetChildrenWithName("Ammount")[0].GetComponent<TextMeshProUGUI>().text = $"{cost.ammount}";
                            costGo.GetChildrenWithName("Icon")[0].GetComponent<Image>().sprite = cost.resource.GetResourceIcon();

                            costGo.SetActive(true);
                        }
                    }

                    if (costs.Length < 3)
                    {
                        actionRow.GetChildByNameRecursively($"CostItem3").SetActive(false);
                        if (costs.Length < 2)
                        {
                            actionRow.GetChildByNameRecursively($"CostItem2").SetActive(false);
                            if (costs.Length < 1)
                            {
                                actionRow.GetChildByNameRecursively($"CostItem1").SetActive(false);
                            }
                        }
                    }

                    name.GetComponent<TextMeshProUGUI>().text = upgrade.GetName();
                    description.GetComponent<TextMeshProUGUI>().text = upgrade.GetDescription();

                    buyButton.GetComponent<Button>().onClick.AddListener(() =>
                    {
                        ch.ApplyUpgrade(upgrade);
                        //Gamesystem.Instance.ContextMenuManager.CloseOpenObjectContextMenu();
                        FillEntityInfoTab(infoPanel);
                    });

                    actionRow.SetActive(true);
                }
            }

            panelGo = infoPanel.GetChildByNameRecursively("ItemActionsPanel");

            foreach (Transform child in panelGo.transform)
            {
                if(child.gameObject != Gamesystem.Instance.MapEditor.entityClickActionTemplate) GameObject.Destroy(child.gameObject);
            }

            if (GetContextActions() != null)
            {
                foreach (ContextAction action in GetContextActions())
                {
                    var actionRow = Instantiate(Gamesystem.Instance.MapEditor.entityClickActionTemplate, panelGo.transform);

                    var icon = actionRow.GetChildrenWithName("Icon").First();
                    var button = actionRow.GetChildrenWithName("Button").First();

                    var sprite = action.Icon;
                    icon.GetComponent<Image>().sprite = sprite;

                    button.GetComponentInChildren<TextMeshProUGUI>().text = action.Label;

                    button.GetComponent<Button>().onClick.AddListener(() =>
                    {
                        action.Action(this);

                        if (action.closeInfoWindowAfterClick)
                        {
                            Gamesystem.Instance.ContextMenuManager.CloseOpenObjectContextMenu();
                        }
                        else
                        {
                            FillEntityInfoTab(infoPanel);
                        }
                    });

                    actionRow.SetActive(true);
                }
            }

            Gamesystem.Instance.ContextMenuManager.tooltipNeedsRebuild = true;
        }

        public void OnContextMenuAction()
        {
            Gamesystem.Instance.ContextMenuManager.OnActionClicked();
        }

        public virtual Entity GetRepresentingEntity()
        {
            return this;
        }

        public virtual Entity GetAttackThisEntity()
        {
            return this;
        }

        public virtual bool CanGenerateAggressionInOthers()
        {
            return true;
        }

        public virtual void DeleteMe()
        {
            GameObject.Destroy(this.gameObject);
        }

        public virtual void OnDestroy()
        {
            if (CanRegisterObject())
            {
                UnregisterObject();
            }

            Clear();

            if (IsSelected)
            {
                IsSelected = false;
            }

            CancelInvoke();
        }

        public bool IsSelected
        {
            get
            {
                return isSelected;
            }
            set 
            {
                isSelected = value;
                OnSelected(value);
            }
        }

        public virtual bool CanBeSelected()
        {
            if (!isAlive) return false;

            return true;
        }

        public virtual void OnSelected(bool selected)
        {
            //gameObject.GetComponent<SpriteRenderer>().color = selected ? Color.blue : Color.white;

            var renderer = GetComponent<SpriteRenderer>();

            if (selected)
            {
                if (selectedIndicator != null)
                {
                    selectedIndicator.SetActive(true);
                }
                else
                {
                    renderer.material = Gamesystem.Instance.selectedMaterial;
                }
            }
            else
            {
                if (selectedIndicator != null)
                {
                    selectedIndicator.SetActive(false);
                }
                else
                {
                    renderer.material = defaultMaterial;
                }
            }
        }

        public virtual void OnHoverSelected(bool selected)
        {
            //gameObject.GetComponent<SpriteRenderer>().color = selected ? Color.blue : Color.white;

            if (this is Projectile) return;

            if (IsSelected && selectedIndicator == null) return;

            var renderer = GetComponent<SpriteRenderer>();

            if (renderer != null && selected)
            {
                renderer.material = Gamesystem.Instance.hoverSelectedMaterial;
            }
            else
            {
                renderer.material = defaultMaterial;
            }
        }

        public virtual int GetProjectileCollideWithDeadAndCancelBodyChance()
        {
            return 0;
        }

        public virtual int GetProjectileColliderWithDeadBodyAndAlterDamageChance()
        {
            return 0;
        }

        public virtual float GetProjectileCollideWithDeadBodyAlterMul()
        {
            return 1f;
        } 

        public virtual void OnEnable()
        {

        }
 
        public virtual void OnDisable()
        {

        }

        public Transform GetTransform()
        {
            return transform;
        }

        public virtual void OnAnimationEvent(int eventId)
        {

        }

        public Vector3Int GetTilePosition(Tilemap tilemap)
        {
            return tilemap.WorldToCell(this.GetPosition());
        }

        public void SetSavedEntityId(long entityId)
        {
            this.entityId = entityId;
        }

        public virtual long GetSavedEntityId()
        {
            return entityId;
        }

        public bool CanRegisterObject()
        {
            return !isBuildingPlaceholder;
        }

        public virtual void OnNight()
        {
            if(GetComponent<LightingCollider2D>() != null)
                GetComponent<LightingCollider2D>().enabled = true;

            if(GetComponent<DayLightingCollider2D>())
                GetComponent<DayLightingCollider2D>().enabled = false;
        }

        public virtual void OnDay()
        {
            if(GetComponent<LightingCollider2D>() != null)
                GetComponent<LightingCollider2D>().enabled = false;

            if(GetComponent<DayLightingCollider2D>())
                GetComponent<DayLightingCollider2D>().enabled = true;
        }

        public virtual void SetCarriedBy(Entity entity)
        {
            carriedBy = entity;
        }

        public virtual void OnCarried()
        {

        }

        public virtual void OnDropped()
        {

        }

        public virtual Vector3 GetCarryPoint()
        {
            return transform.position;
        }

        public virtual void RemovePhysics()
        {
            foreach (Collider2D component in GetComponents<Collider2D>())
            {
                component.enabled = false;
            }
        }

        public virtual void AddPhysics()
        {
            foreach (Collider2D component in GetComponents<Collider2D>())
            {
                component.enabled = true;
            }
        }

        public virtual string GetInfoPanelTitle()
        {
            return null;
        }

        public virtual string GetInfoPanelStatsDescription()
        {
            return null;
        }

        public virtual string GetInfoPanelBriefDescription()
        {
            return null;
        }

        public virtual List<Entity> DropOnKill()
        {
            return null;
        }

        public virtual IEnumerable<string> GetAdminInfoPanel()
        {
            return Enumerable.Empty<string>();
        }

        public virtual List<Upgrade> GetAvailableUpgrades()
        {
            return null;
        }

        public virtual IEnumerable<ContextAction> GetContextActions()
        {
            return Enumerable.Empty<ContextAction>();
        }

        public virtual void Message(string msg, float lifetime=1f, float startTime=0f)
        {
            Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), msg, lifetime, true, startTime);
        }

        //TODO davkovat - pri auto palbe jen prvni a pak kazdy n-ty vystrel, aby to nebylo moc narocne
        public virtual void EmitSound(int intensity)
        {
            if (intensity < 10) return;

            foreach (Zombie zombie in Gamesystem.Instance.GameobjectHolder.zombies)
            {
                if (!zombie.isAlive || !zombie.CanHearSound()) continue;

                var dist = Utils.Dist2(zombie.GetPosition(), this.GetPosition());

                zombie.OnHearSound(this, (int) Utils.GetSoundIntensity(intensity, dist));
            }
        }

        public virtual void OnDrawGizmos()
        {
        }

        public virtual void OnDrawGizmosSelected()
        {
        }

        public virtual void OnEntityInfoOpen(bool b)
        {

        }

        public virtual Seeker GetSeeker()
        {
            return null;
        }

        public virtual bool IsFogOfWarVisible()
        {
            if (fowEvents == null) return true;

            return currentlyVisibleDueToFow;
        }

        public virtual void OnFogOfWarEnter()
        {
            currentlyVisibleDueToFow = true;
        }

        public virtual void OnFogOfWarExit()
        {
            currentlyVisibleDueToFow = false;
        }

        public virtual void StartCheckAffectedValidityCoroutine()
        {
            if (affectedCoroutineCheckActive) return;

            affectedCoroutineCheckActive = true;

            StartCoroutine(CheckAffectedValidityCoroutine());
        }

        private IEnumerator CheckAffectedValidityCoroutine()
        {
            var slowedDownList = GetAffectedList();

            if (slowedDownList != null)
            {
                while (slowedDownList.Count > 0)
                {
                    bool wait = true;
                    foreach (var entity in slowedDownList)
                    {
                        if (!IsStillAffectedByThis(entity))
                        {
                            ApplyAffectedBonuses(entity, false);
                            slowedDownList.Remove(entity);
                            wait = false;
                            break;
                        }
                    }

                    if (wait)
                    {
                        yield return new WaitForSeconds(affectedValidityCheckInterval);
                    }
                }
            }

            affectedCoroutineCheckActive = false;
        }

        public virtual bool IsStillAffectedByThis(Entity entity)
        {
            return false;
        }

        public virtual List<Entity> GetAffectedList()
        {
            return null;
        }

        public virtual void AddAffectd(Entity e)
        {
        }

        public virtual void ApplyAffectedBonuses(Entity e, bool val)
        {

        }

        public virtual void RemoveAffected(Entity e)
        {
        }

        public virtual Collider2D GetTriggerCollider()
        {
            return triggerCollider;
        }

        public virtual Collider2D GetPhysicsCollider()
        {
            return physicsCollider;
        }

        public virtual void SetRooted(bool b, Entity affector)
        {
            
        }

        public virtual void ApplyCollisionDamage(Entity collidedWith, float velocity)
        {

        }

        public virtual int GetCollisionDamage(float velocity)
        {
            return (int) velocity;
        }

        public virtual void OnPlayerDestroy()
        {
            var item = Gamesystem.Instance.MapEditor.GetBuildMenuItem(prefabId);

            if (item != null)
            {
                var cost = item.sellItems;

                foreach (var itemCost in cost)
                {
                    Gamestatus.Instance.AddResource(itemCost.ammount, itemCost.resource, true, true);
                }
            }
        }
        
        public virtual void SaveReferences()
        {
        }

        public virtual void RestoreReferences()
        {
        }


        public abstract void RegisterObject(GameObject prefab);
        public abstract void UnregisterObject();
    }
}
