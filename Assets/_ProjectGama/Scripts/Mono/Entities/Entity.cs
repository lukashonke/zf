using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Common.Aiming;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.AmmoEffects;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.MapEditors;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using FoW;
using Michsky.UI.ModernUIPack;
using Newtonsoft.Json;
using Pathfinding;
using Shapes;
using Sirenix.OdinInspector;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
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
        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][HorizontalGroup("BALANCE/CurrentHp")][Tooltip("How much health points does the entity currently have")][ProgressBar(0, "maxHp", 1, 0, 0, Height = 20)]
        public int hp;
        [JsonProperty] [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [HorizontalGroup("BALANCE/CurrentArmor")] [ProgressBar(0, "maxArmor", 1, 1, 0)][Tooltip("How much armor points does the entity currently have")]
        public int armor;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][HorizontalGroup("BALANCE/MaxHp")][MinValue(0)][MaxValue(1000000)][Tooltip("Max number of health points")][Upgradable]
        public int maxHp;
        [JsonProperty] [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] [HorizontalGroup("BALANCE/MaxHp")] [Tooltip("How much armor points does the entity currently have")]
        public int maxArmor;
        
        
        [HideInInspector][FoldoutGroup("References")] public Rigidbody2D rb;
        [HideInInspector] public bool hasRb;
        [FoldoutGroup("References")][ReadOnly] public GameObject parentEntity;
        [FoldoutGroup("References")][ReadOnly] public Entity parentEntityEntity;
        [HideInInspector][FoldoutGroup("References")] public Collider2D triggerCollider; // if entity has a trigger collider, its here. Otherwise any other collider is here
        [HideInInspector][FoldoutGroup("References")] public Collider2D physicsCollider; // if entity has a non-Trigger collider, its here. Otherwise any collider is here.
        [HideInInspector][FoldoutGroup("References")] public FogOfWarEvents fowEvents; // fog of war event subscriberCh

        [HideInInspector][FoldoutGroup("References")] public Statusbar statusbar;
        
        [HideInInspector][FoldoutGroup("References")]public StatusbarData healthBar;
        
        [HideInInspector][FoldoutGroup("References")] protected GameObject selectedIndicator;
        
        [HideInInspector][FoldoutGroup("References")] public SpriteRenderer spriteRenderer;
        
        [HideInInspector][FoldoutGroup("References")] public CompositeStructure parentCompositeStructure;
        
        [FoldoutGroup("References")]
        public GameObject minimapBlipPrefab;

        [SoundGroup] [FoldoutGroup("Sounds")] public string onBuiltSound;
        [SoundGroup] [FoldoutGroup("Sounds")] public string onDieSound;
        [SoundGroup] [FoldoutGroup("Sounds")] public string onArrowHitSound;
        [SoundGroup] [FoldoutGroup("Sounds")] public string onGunHitSound;
        [SoundGroup] [FoldoutGroup("Sounds")] public string onArrowHitWhenDeadSound;
        [SoundGroup] [FoldoutGroup("Sounds")] public string onGunHitWhenDeadSound;
        [SoundGroup] [FoldoutGroup("Sounds")] public string onChickenHitSound;

        [JsonProperty][FoldoutGroup("Object")] [Tooltip("Required for save / load functionality. The enum is there only to reserve 'unique IDs' for prefabs. ")]
        public PrefabIds prefabId;
        [FoldoutGroup("Object")][Tooltip("ID of the living entity")][ReadOnly]
        public long entityId;

        [HideInInspector][Tooltip("If true, this is not a real living object, but only a half faded out 'placeholder' that the player is currently building")]
        public bool isBuildingPlaceholder = false;
        [JsonProperty][HideInInspector][Tooltip("If true, this entity is registered in the GameobjectHolder and its reference is stored and accessable.")]
        public bool isRegistered = false;

        [JsonProperty][FoldoutGroup("Main")][Tooltip("Whether this entity is in the zombie team or in the player's team. Affects who this entity attacks.")]
        public Team team;

        [FoldoutGroup("Main")][Tooltip("How many AP are generated when this entity spawns.")]
        public int activityPoints = 0;

        /// <summary>
        /// relative size of this entity. 
        /// Default is 1. 
        /// If bigger, it is easier to be hit by projectiles, if smaller, it is more difficult.
        /// </summary>
        [JsonProperty][FoldoutGroup("Main")][Tooltip("Default 1. Affects accuracy of projectiles, etc. Bigger entities are easier to hit. Smaller are more difficult to hit.")]
        public float physicalSize = 1;

        [JsonProperty][FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("Default 1. Affects physical pushing of this entity. This value affects RigidBody2D mass making this object physically heavier.")]
        public float physicalWeight = 1;

        [JsonProperty] [FoldoutGroup("Health")] [ReadOnly] [Tooltip("Specifies if entity is alive or dead.")]
        public bool isAlive;

        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable] public int armorStrength = 0;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public ArmorType armorType;
        
        [FoldoutGroup(Constants.balancePrefabTabName)][Upgradable][Tooltip("TODO")]
        public AttackType attackType;

        #if UNITY_EDITOR
        [FoldoutGroup("AI")][Tooltip("List of entities that currently have this entity as attack target.")]
        public List<Entity> attackers = new List<Entity>(); // list is visible in Unity Editor
        #else
        public HashSet<Entity> attackers = new HashSet<Entity>(); // use more performant hashset on production build
        #endif

        [HideInInspector][Tooltip("Stored size of attackers of make accessing it fast.")]
        public int attackersCount;

        [StoreEntityReferenceUsing(nameof(carriedById))][FoldoutGroup("Main")][Tooltip("Who is currently carrying this entity")][ReadOnly]
        public Entity carriedBy = null;
        [JsonProperty][HideInInspector] 
        public long carriedById;

        [JsonProperty] [FoldoutGroup("Main")] [Tooltip("Which entity marked this entity as target for carrying. Used as 'reservation' for pick up and carry.")][ReadOnly]
        public long? markedCarriedById = null;

        [JsonProperty] [FoldoutGroup("Main")] [Tooltip("TODO")][ReadOnly]
        public long? drawnById = null;

        [FoldoutGroup("Main")][Tooltip("Is this entity visible in fog of war?")][ReadOnly]
        public bool currentlyVisibleDueToFow;

        [FoldoutGroup("Main")][Tooltip("Point towards which this entity is ALWAYS rotated (including when moving). Used eg. when shooting at a target.")][ReadOnly]
        public Vector3? rotationTarget;

        [FoldoutGroup("Main")][Tooltip("Points towards which this entity is rotated ONLY if it has nothing to do.")][ReadOnly]
        public IdleRotationTarget? idleRotationTarget;

        [FoldoutGroup("Main")][Upgradable][Tooltip("If true, this entity is not built instantly.")]
        public bool builtByWorker;

        [FoldoutGroup("Main")][Upgradable][Tooltip("How much build capacity tokens this entity consumes when built by player.")]
        public int buildCapacityTokens = 0;

        //TODO was replaced by PriceSettings, delete when confirmed as replaced
        [HideInInspector][FoldoutGroup("Main")][Upgradable][ShowIf("builtByWorker")][Tooltip("How long does it take to build this entity by a worker (or automatically).")]
        public float buildDuration = 4f;
        
        [HideInInspector]
        public PlayerAimingState aimingState;
        public EntityEffects effects;
        public bool HasKillIndicator = false;
        
        /// <summary>
        /// saved material of this entity
        /// </summary>
        public Material defaultMaterial;
        
        protected PlayerAiming aiming;
        
        protected bool affectedCoroutineCheckActive = false;
        protected float affectedValidityCheckInterval = .5f;

        private bool isSelectedByPlayer;

        protected bool hoverSelectedCalculactorActive;
        protected bool onHoverSelected;
        protected bool onEntityInfoOpened;

        [ReadOnly][FoldoutGroup("Movement")][Tooltip("If true, this entity can walk 'inside walls'.")]
        public bool hasColliderWithWallsDisabled = false;

        [ReadOnly][FoldoutGroup("Main")][Tooltip("If true, this entity was constructed or purchased by Player ingame.")]
        public bool builtByPlayer = false;

        private Dictionary<LineRenderer, Func<Vector3[]>> lineRenderers;
        
        [HideInInspector]
        public float pushedByTrapTime;
        
        private GameObject minimapBlipInstance;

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
            if (rb != null)
            {
                hasRb = true;
                rb.mass *= physicalWeight;
                if (this is Character)
                {
                    rb.Sleep();
                }
            }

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

            if(maxHp == 0 && hp > 0) Debug.LogWarning($"Entity {this} has zero maxhp. Needs to be corrected");

            isAlive = hp > 0;
            this.spriteRenderer = GetComponent<SpriteRenderer>();

            if (!(this is Projectile) && !(this is Resource))
            {
                parentCompositeStructure = GetComponentInParent<CompositeStructure>();
            }
        }

        /// <summary>
        /// Start is called before the first frame update
        /// </summary>
        public virtual void Start()
        {
            statusbar = this.gameObject.GetComponent<Statusbar>();
            if (statusbar != null)
            {
                GameobjectHolder.Instance.AddStatusBar(statusbar);
                
                healthBar = statusbar.LoadBar(StatusbarTypes.Health, false);
                if (healthBar != null)
                {
                    healthBar.maxValue = maxHp;
                    healthBar.value = hp;
                }
            }
            
            fowEvents = this.gameObject.GetComponent<FogOfWarEvents>();
            
            OnEnvironmentStateChange(Gamestatus.Instance.environmentState);

            if (!isAlive)
            {
                OnDie(null);
            }

            if (activityPoints > 0)
            {
                Gamestatus.Instance.AddActivityPoints(activityPoints, false);
            }
            
            if (minimapBlipPrefab != null)
            {
                var go = Instantiate(minimapBlipPrefab, Vector3.zero, quaternion.identity, this.transform);
                go.transform.parent = this.transform;
                go.transform.localPosition = Vector3.zero;

                minimapBlipInstance = go;
            }
            
            if (CanRegisterObject())
            {
                OnEntityCreated();
                
                GameobjectHolder.Instance.entities.Add(this);
            }
        }

        public virtual void DoFixedUpdate()
        {
        }

        // Update is called once per frame
        public virtual void DoUpdate()
        {
            //Debug.DrawLine(this.transform.position, this.transform.position + GetForwardVector(), Color.red, 1f);

            if (lineRenderers != null)
            {
                foreach (var kp in lineRenderers)
                {
                    var val = kp.Value();
                    kp.Key.positionCount = val.Length;
                    kp.Key.SetPositions(val);
                }
            }
        }

        public virtual void OnPostRender()
        {

        }

        /// <summary>
        /// get world position of this entity. 
        /// If this entity has a RigidBody, returns position of RigidBody.
        /// </summary>
        public virtual Vector3 GetPosition()
        {
            if (hasRb) return this.rb.position;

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

        /// <summary>
        /// if true, entity uses a Bounds object to define its outer border, instead of collider. 
        /// Used on walls for some functions (go to wall - we want player to go to some point near the wall, not to hit the wall border itself)
        /// </summary>
        public virtual bool HasBoundsBox()
        {
            return false;
        }

        /// <summary>
        /// if HasBoundsBox() == true, returns the Bounds to represent outer border of the Entity.
        /// Bounds jsou vetsinou trochu vetsi, nez hlavni collider objektu. 
        /// </summary>
        public virtual Bounds GetBoundsBox()
        {
            //TODO cache
            return default(Bounds);
        }

        /// <summary>
        /// Gets closes point from the 'from' position to the collider of this object.
        /// In other words, returns nearest edge point of this object. 
        /// </summary>
        public Vector3 GetBoundsPosition(Vector2 from, bool useBoundsBox=false)
        {
            if (triggerCollider == null) return GetPosition();

            if (useBoundsBox && HasBoundsBox())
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

        /// <summary>
        /// physical collision event called from an object that is set to notify this entity about collisions.
        /// Example: a weapon attached to a character
        /// </summary>
        public virtual void OnNotifiedCollisionEnter2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            
        }

        /// <summary>
        /// physical collision event called from an object that is set to notify this entity about collisions.
        /// Example: a weapon attached to a character
        /// </summary>
        public virtual void OnNotifiedCollisionExit2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            
        }

        /// <summary>
        /// physical collision event called from an object that is set to notify this entity about collisions.
        /// Example: a weapon attached to a character
        /// </summary>
        public virtual void OnNotifiedCollisionStay2D(NotifyParentAboutCollisions collision, Collision2D collision2D)
        {
            
        }

        /// <summary>
        /// trigger collision event called from an object that is set to notify this entity about collisions.
        /// Example: a weapon attached to a character
        /// </summary>
        public virtual void OnNotifiedTriggerEnter2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {
            
        }

        /// <summary>
        /// trigger collision event called from an object that is set to notify this entity about collisions.
        /// Example: a weapon attached to a character
        /// </summary>
        public virtual void OnNotifiedTriggerExit2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {

        }

        /// <summary>
        /// trigger collision event called from an object that is set to notify this entity about collisions.
        /// Example: a weapon attached to a character
        /// </summary>
        public virtual void OnNotifiedTriggerStay2D(NotifyParentAboutCollisions notifyParentAboutCollisions, Collider2D collision)
        {

        }

        /// <summary>
        /// called when this Entity kills another Entity
        /// </summary>
        /// <param name="target">entity killed by this entity</param>
        public virtual void OnKill(Entity target)
        {

        }

        public ReceiveDamageResult ReceiveCalculateDamage(int damage, Entity dealer, bool isCritical,
            Vector3 damageLocation, AttackType attackType)
        {
            Utils.CalculateFinalDamage(ref damage, isCritical, attackType, this, dealer);
            var result = this.ReceiveDamage(damage, dealer, isCritical, damageLocation, attackType);
            return result;
        }

        /// <summary>
        /// apply damage to this entity
        /// </summary>
        /// <param name="damage">ammount of damage</param>
        /// <param name="dealer">who applied the damage. Can be null</param>
        public virtual ReceiveDamageResult ReceiveDamage(int damage, Entity dealer, bool isCritical, Vector3 damageLocation, AttackType attackType)
        {
            if (isAlive)
            {
                int toDamage = damage;

                if (armor > 0)
                {
                    if (armor >= damage)
                    {
                        armor -= damage;
                        toDamage = 0;
                    }
                    else
                    {
                        armor = 0;
                        toDamage = damage - armor;
                    }
                }

                hp -= toDamage;

                UpdateHealthBar();
                
                if (isCritical)
                {
                    Gamesystem.Instance.TextManager.Add($"{damage}", damageLocation, TextManagerKeys.keyCrit);
                }
                else
                {
                    var damageMultiplierType =
                        Gamesystem.Instance.damageSettings.GetDamageMultiplierType(attackType, this.armorType);

                    switch (damageMultiplierType)
                    {
                        case DamageMulType.HighResistance:
                            Gamesystem.Instance.TextManager.Add($"{damage}", damageLocation, TextManagerKeys.KeyDmgHighResistance);
                            break;
                        case DamageMulType.MediumResistance:
                            Gamesystem.Instance.TextManager.Add($"{damage}", damageLocation, TextManagerKeys.KeyDmgMediumResistance);
                            break;
                        case DamageMulType.LowResistance:
                            Gamesystem.Instance.TextManager.Add($"{damage}", damageLocation, TextManagerKeys.KeyDmgLowResistance);
                            break;
                        case DamageMulType.HighWeakness:
                            Gamesystem.Instance.TextManager.Add($"{damage}", damageLocation, TextManagerKeys.KeyDmgHighVulnerability);
                            break;
                        case DamageMulType.MediumWeakness:
                            Gamesystem.Instance.TextManager.Add($"{damage}", damageLocation, TextManagerKeys.KeyDmgMediumVulnerability);
                            break;
                        case DamageMulType.LowWeakness:
                            Gamesystem.Instance.TextManager.Add($"{damage}", damageLocation, TextManagerKeys.KeyDmgLowVulnerability);
                            break;
                        case DamageMulType.Neutral:
                        default:
                            Gamesystem.Instance.TextManager.Add($"{damage}", damageLocation, TextManagerKeys.keyDmgNormal);
                            break;
                    }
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

            return new ReceiveDamageResult() { canPlayAdditionalHitEffect = PlayAdditionalEffectWhenThisEntityIsHit() };
        }
        public virtual bool ReceiveHeal(int heal, Entity dealer, bool isCritical, Vector3 damageLocation)
        {
            var healBy = heal;
            if (isAlive)
            {
                if(maxHp > hp)
                {
                    if(maxHp > (hp + healBy))
                    {
                        hp += healBy;
                    } 
                    else
                    {
                        hp = maxHp;
                    }                    

                    UpdateHealthBar();
                }                
            }
            return true;
        }

        /// <summary>
        /// called when this entity dies. 
        /// </summary>
        /// <param name="killer">who killed this entity (who gave damage to it last)</param>
        public virtual void OnDie(Entity killer)
        {
            if (statusbar != null)
            {
                statusbar.HideAll();
            }

            if (minimapBlipInstance != null)
            {
                Destroy(minimapBlipInstance);
            }
        }

        /// <summary>
        /// returns vector pointing in the direction of this entity's rotation
        /// </summary>
        public virtual Vector3 GetForwardVector()
        {
            return Utils.GetHeading(this.transform);
        }

        /// <summary>
        /// returns vector pointing in the direction of this entity's rotation AND rotates this vector by specified angle in degrees
        /// </summary>
        public Vector3 GetForwardVector(float angle)
        {
            if (angle == 0)
                return GetForwardVector();

            return Quaternion.Euler(new Vector3(0, 0, angle)) * GetForwardVector();
        }

        public Vector3 GetForwardVector(Quaternion fromRotation, float angle)
        {
            if (angle == 0)
                return Utils.GetHeading(fromRotation);

            return Quaternion.Euler(new Vector3(0, 0, angle)) * Utils.GetHeading(fromRotation);
        }

        public void SetRotation(Quaternion newRot)
        {
            if (hasRb)
            {
                this.rb.transform.rotation = newRot;
            }
            else
            {
                this.transform.rotation = newRot;
            }
        }

        public void SetTransformRotation(Quaternion newRot)
        {
            //TODO what if this entity does not have RB

            this.transform.rotation = newRot;
        }

        /// <summary>
        /// Returns true if this entity is friendly with the 'target' entity and should not attack it
        /// </summary>
        public virtual bool IsFriendly(Entity target)
        {
            if (target is NaturalObject) return true;

            return this.team == target.team;
        }

        /// <summary>
        /// Creates Bounds around the Entity position.
        /// Used to find Pathfinding points near the Entity.
        /// </summary>
        public virtual Bounds GetPathfindingBounds()
        {
            var xpos = this.GetPosition();

            var bounds = new Bounds(xpos, new Vector3(this.transform.localScale.x, this.transform.localScale.y));

            return bounds;
        }

        /// <summary>
        /// called to modify Pathfinding nodes by this Entity.
        /// Eg. Set them unwalkable, change tag, etc.
        /// </summary>
        public virtual void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            Debug.Log("update graphs");
            //AstarPath.active.UpdateGraphs(bounds);
            //AstarPath.active.FlushGraphUpdates();
        }

        /// <summary>
        /// Set target towards which this Entity should attempt to rotate
        /// </summary>
        public void SetRotationTarget(Vector3? position)
        {
            rotationTarget = position;
        }

        public virtual bool CanRotateToRotationTarget()
        {
            return true;
        }

        /// <summary>
        /// called when this entity is about to be removed from the world (OnDestroy)
        /// </summary>
        public void Clear()
        {
            StopAllCoroutines();
        }

        /// <summary>
        /// returns Entity which is the main owner and creator of this entity
        /// </summary>
        public virtual Entity GetRepresentingEntity()
        {
            return this;
        }

        /// <summary>
        /// returns entity which is set as Attack target when someone wants to attack this entity.
        /// </summary>
        public virtual Entity GetAttackThisEntity()
        {
            return this;
        }

        /// <summary>
        /// If false, this entity can never generate any aggression in others in a standard way.
        /// Does not mean this entity cannot be attacked or set as someone's attack target.
        /// </summary>
        public virtual bool CanGenerateAggressionInOthers()
        {
            return true;
        }

        public virtual bool CanRandomRageMoveToThisEntity()
        {
            return true;
        }

        public virtual void OnPlaceholderStart()
        {

        }

        public virtual void OnPlaceholderUpdate(Vector3 position)
        {

        }

        public virtual void OnPlaceholderEnd()
        {

        }

        public virtual void UpdatePlaceholderUpdater(PlaceholderUpdater updater)
        {

        }

        /// <summary>
        /// method to destroy this entity from the game world
        /// </summary>
        public virtual void DeleteMe()
        {
            if (statusbar != null)
            {
                GameobjectHolder.Instance.RemoveStatusBar(statusbar);

                statusbar.DeleteMe();
            }
            
            Gamestatus.Instance.OnEntityDestroyed(this);

            GameObject.Destroy(this.gameObject);
        }

        /// <summary>
        /// called when Unity destroys this MonoBehaviour
        /// </summary>
        public virtual void OnDestroy()
        {
            if (CanRegisterObject())
            {
                UnregisterObject();
                OnEntityDestroyed();
                
                GameobjectHolder.Instance.entities.Remove(this);
            }

            Clear();

            if (IsSelectedByPlayer)
            {
                Gamesystem.Instance.GameobjectSelector.selectedEntities.Remove(this);
                IsSelectedByPlayer = false;
            }

            CancelInvoke();
        }

        /// <summary>
        /// if player selected this entity via drag n drop selection
        /// </summary>
        public bool IsSelectedByPlayer
        {
            get
            {
                return isSelectedByPlayer;
            }
            set 
            {
                isSelectedByPlayer = value;
                OnSelectedByPlayer(value);
            }
        }

        /// <summary>
        /// if this entity can be selected via drag n drop
        /// </summary>
        public virtual bool CanBeSelectedByPlayer()
        {
            if (!isAlive) return false;

            return true;
        }

        /// <summary>
        /// called when this entity was selected via drag n drop
        /// </summary>
        /// <param name="selected">true if selected, false if unselected</param>
        public virtual void OnSelectedByPlayer(bool selected)
        {
            var renderer = GetComponent<SpriteRenderer>();

            if (selected)
            {
                if (selectedIndicator != null)
                {
                    selectedIndicator.SetActive(true);
                }
                else
                {
                    renderer.material = Gamesystem.References.selectedMaterial;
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

            if (!hoverSelectedCalculactorActive)
            {
                StartCoroutine(OnMouseHoverSelectedEnumerator());
            }
        }

        public virtual void OnMouseHovered(bool selected)
        {
            if (this is Projectile) return;

            if (parentCompositeStructure != null)
            {
                if (parentCompositeStructure.OnCompositeStructureHovered(selected))
                {
                    return;
                }
            }

            this.onHoverSelected = selected;

            if (!hoverSelectedCalculactorActive)
            {
                StartCoroutine(OnMouseHoverSelectedEnumerator());
            }

            if (IsSelectedByPlayer && selectedIndicator == null) return;

            SetHoverSelected(selected);

            return;
        }

        public void SetHoverSelected(bool selected)
        {
            var renderer = GetComponent<SpriteRenderer>();

            if (renderer != null)
            {
                if (selected)
                {
                    renderer.material = Gamesystem.References.hoverSelectedMaterial;
                }
                else
                {
                    renderer.material = defaultMaterial;
                }
            }
        }

        /// <summary>
        /// Chance that a dead body of this entity will stop a projectile if it passes thru
        /// </summary>
        public virtual int GetProjectileCollideWithDeadAndCancelBodyChance()
        {
            return 0;
        }

        /// <summary>
        /// Chance that projectile passing thru this dead body will change projectile damage
        /// </summary>
        public virtual int GetProjectileColliderWithDeadBodyAndAlterDamageChance()
        {
            return 0;
        }

        /// <summary>
        /// Projectile damage is multiplied by this value if it passes thru this dead body
        /// </summary>
        public virtual float GetProjectileCollideWithDeadBodyAlterMul()
        {
            return 1f;
        } 

        /// <summary>
        /// This function is called when the object becomes enabled and active
        /// </summary>
        public virtual void OnEnable()
        {
            Camera.onPostRender += DrawShapes;
        }
 
        /// <summary>
        /// This function is called when the behaviour becomes disabled.
        /// This is also called when the object is destroyed and can be used for any cleanup code.
        /// When scripts are reloaded after compilation has finished, OnDisable will be called, followed by an OnEnable after the script has been loaded.
        /// </summary>
        public virtual void OnDisable()
        {
            Camera.onPostRender -= DrawShapes;
        }

        public virtual void DrawShapes(Camera camera)
        {

        }

        public Transform GetTransform()
        {
            return transform;
        }

        /// <summary>
        /// method that receives events from animations. Such as 'when melee attack animation ends', it calls this method, in order to apply to real damage.
        /// </summary>
        public virtual void OnAnimationEvent(int eventId)
        {

        }

        /// <summary>
        /// transforms the world position of this entity into a tile position
        /// </summary>
        /// <param name="tilemap"></param>
        public Vector3Int GetTilePosition(Tilemap tilemap)
        {
            return tilemap.WorldToCell(this.GetPosition());
        }

        public virtual Vector3Int[] GetMultipleTilePositions()
        {
            return null;
        }

        public void SetEntityId(long entityId)
        {
            this.entityId = entityId;
        }

        public new virtual long GetEntityId()
        {
            return entityId;
        }

        /// <summary>
        /// if true, reference to this entity can be registered into GameobjectHolder (and stored when save/laoding the game)
        /// </summary>
        public bool CanRegisterObject()
        {
            return !isBuildingPlaceholder;
        }

        public virtual void OnEnvironmentStateChange(EnvironmentState newState, EnvironmentState? previousState = null)
        {
            
        }

        /// <summary>
        /// sets this Entity as physically carried by another entity.
        /// Example: worker carrying this dead body
        /// </summary>
        public virtual void SetCarriedBy(Entity entity)
        {
            carriedBy = entity;
        }

        /// <summary>
        /// called when this Entity starts being carried
        /// </summary>
        public virtual void OnCarried()
        {
            var renderer = GetComponent<SpriteRenderer>();

            if (renderer != null)
            {
                renderer.enabled = false;
            }
        }

        /// <summary>
        /// called when this entity is dropped on the ground (stops being carried)
        /// </summary>
        public virtual void OnDropped()
        {
            var renderer = GetComponent<SpriteRenderer>();

            if (renderer != null)
            {
                renderer.enabled = true;
            }
        }


        /// <summary>
        /// returns position where carried entity is 'positioned'. 
        /// Can be position of hands, position of a cart dragged by worker, etc
        /// </summary>
        public virtual Vector3 GetCarryObjectsHoldingPoint()
        {
            return transform.position;
        }

        /// <summary>
        /// remove or disable all physics related components of this entity.
        /// </summary>
        public virtual void RemovePhysics()
        {
            foreach (Collider2D component in GetComponents<Collider2D>())
            {
                component.enabled = false;
            }
        }

        /// <summary>
        /// (re)enable or give physics related components to this entity
        /// </summary>
        public virtual void AddPhysics()
        {
            foreach (Collider2D component in GetComponents<Collider2D>())
            {
                component.enabled = true;
            }
        }

        /// <summary>
        /// returns UI friendly title of this entity
        /// </summary>
        public virtual string GetEntityUiTitle()
        {
            var nameData = Gamesystem.Instance.nameSettings.GetNameData(prefabId);
            return nameData?.name;
        }

        /// <summary>
        /// returns UI friendly quick description of most important stats of this entity
        /// </summary>
        /// <returns></returns>
        public virtual string GetUiStatsDescription()
        {
            return null;
        }

        /// <summary>
        /// returns brief UI friendly description of this entity
        /// </summary>
        public virtual string GetUiDescription()
        {
            var nameData = Gamesystem.Instance.nameSettings.GetNameData(prefabId);
            if (nameData == null) return "Unknown";
            
            var retValue = nameData.shortDescription 
                           + (!string.IsNullOrEmpty(nameData.additionalDescription) ? (System.Environment.NewLine + nameData.additionalDescription) : "");

            return retValue;
        }

        /// <summary>
        /// fill information about entity to a panel which is shown by right clicking the entity (=context menu)
        /// </summary>
        public virtual void FillContextMenuInfoPanel(MapEditor.EntityClickInfoCache infoPanel)
        {
            if (GetEntityUiTitle() != null)
            {
                infoPanel.itemTitle.GetComponent<TextMeshProUGUI>().text = GetEntityUiTitle();
            }
            else
            {
                infoPanel.itemTitle.GetComponent<TextMeshProUGUI>().text = "Info";
            }
            
            var nameData = Gamesystem.Instance.nameSettings.GetNameData(prefabId);
            string briefDescription;
            string additionalDescription;
            if (nameData == null)
            {
                briefDescription =  "Unknown";
                additionalDescription = "";
            }
            else
            {
                briefDescription = nameData.shortDescription;
                additionalDescription = nameData.additionalDescription;
            }

            if (briefDescription != null)
            {
                infoPanel.itemBriefDescription.GetComponent<TextMeshProUGUI>().text = briefDescription;
            }
            else
            {
                infoPanel.itemBriefDescription.GetComponent<TextMeshProUGUI>().text = "";
            }
            
            if (additionalDescription != null)
            {
                infoPanel.itemAdditionalDescription.GetComponent<TextMeshProUGUI>().text = additionalDescription;
            }
            else
            {
                infoPanel.itemAdditionalDescription.GetComponent<TextMeshProUGUI>().text = "";
            }

            SetupContextMenuDropdown(infoPanel, 1);
            SetupContextMenuDropdown(infoPanel, 2);

            GameObject panelGo;

            panelGo = infoPanel.upgradesContainer;

            GameObject buildingInfoGo = infoPanel.buildingInfo;

            if (team == Team.Player && IsKnownToPlayer())
            {
                var visible = new List<GameObject>();

                /*if (!Constants.disableAmmoEffects)
                {
                    var ammoEffectGo = panelGo.gameObject.transform.Find("EntityAmmo")?.gameObject;
                    var ammoTypes = GetAvailableAmmoEffects();
                    
                    BaseAmmoEffect ammoEffect = null;
                    if (this is Character ch)
                    {
                        ammoEffect = ch.selectedAmmoEffect;
                        
                        if (ammoEffectGo != null && ammoEffect != null)
                        {
                            if (ammoTypes != null)
                            {
                                visible.Add(ammoEffectGo);

                                var name = ammoEffectGo.GetChildrenWithName("Title").First().gameObject;
                                name.GetComponent<TextMeshProUGUI>().text = ch.selectedAmmoEffect.GetTypeTitle() + ": " + ch.selectedAmmoEffect.GetName();

                                var description = ammoEffectGo.GetChildrenWithName("Description").First().gameObject;
                                description.GetComponent<TextMeshProUGUI>().text = ch.selectedAmmoEffect.GetDescription();

                                var icon = ammoEffectGo.GetChildrenWithName("Icon").First().gameObject;
                                icon.GetComponent<Image>().sprite = ch.selectedAmmoEffect.GetCostResourceType().GetResourceIcon();

                                var cost = ammoEffectGo.GetChildrenWithName("Cost").First().gameObject;

                                if (ch.selectedAmmoEffect.GetCostResourceAmount() > 0)
                                {
                                    cost.GetComponent<TextMeshProUGUI>().text = $"consumes {ch.selectedAmmoEffect.GetCostResourceAmount()} {ch.selectedAmmoEffect.GetCostResourceType().GetResourceUiName()}";
                                }
                                else
                                {
                                    cost.GetComponent<TextMeshProUGUI>().text = $"";
                                }

                                var toggleButton = ammoEffectGo.GetComponent<Button>();
                                toggleButton.enabled = true;
                                toggleButton.onClick.RemoveAllListeners();

                                toggleButton.onClick.AddListener(() =>
                                {
                                    var effectIndex = ch.GetAvailableAmmoEffects().IndexOf(ch.selectedAmmoEffect);

                                    if (effectIndex + 1 < ch.GetAvailableAmmoEffects().Count) effectIndex++;
                                    else effectIndex = 0;

                                    ch.selectedAmmoEffect = ch.GetAvailableAmmoEffects()[effectIndex];

                                    SoundManager.PlaySound(Gamesystem.References.uiClickSoundEffect);

                                    FillContextMenuInfoPanel(infoPanel);
                                });

                                ammoEffectGo.SetActive(true);
                            }
                            else
                            {
                                ammoEffectGo.SetActive(false);
                            }
                        }
                    }
                }*/
                
                var allUpgrades = GetAvailableUpgrades();

                if(this is ICanQueueBuild buildQueue/* && allUpgrades == null*/)
                {
                    panelGo.SetActive(false);
                    buildingInfoGo.SetActive(true);
                    
                    GameObject buildingQueueGo = buildingInfoGo.transform.Find("BuildingQueue").gameObject;

                    var inProgress = buildQueue.GetInProgressBuilds() ?? Enumerable.Empty<ScheduledBuild>();
                    var scheduled = buildQueue.GetScheduledBuilds() ?? Enumerable.Empty<ScheduledBuild>();

                    foreach (ScheduledBuild builds in inProgress.Union(scheduled))
                    {
                        if (builds.progressDisplayGo == null)
                        {
                            var newGo = Instantiate(Gamesystem.Instance.MapEditor.entityBuildQueueItemTemplate, buildingQueueGo.transform);
                            
                            newGo.SetActive(true);

                            var button = newGo.GetComponent<Button>();
                            var icon = newGo.transform.Find("Icon").gameObject;

                            icon.GetComponent<Image>().sprite = builds.menuItem.icon != null ? builds.menuItem.icon : Gamesystem.Instance.visualSettings.prefabIcons[builds.menuItem.id];

                            button.GetComponent<Button>().onClick.AddListener(() =>
                            {
                                builds.Abort();
                            });
                            
                            builds.InitializeStatusGameobject(newGo);
                        }
                    }
                }
                else
                {
                    var purchasedUpgrades = GetUpgrades();
                    var purchasableUpgrades = CharUtils.GetAvailableUpgrades(this, allUpgrades);

                    if (allUpgrades != null)
                    {
                        panelGo.SetActive(true);
                        buildingInfoGo.SetActive(false);
                        
                        foreach (PurchasableWrapper upgrade in allUpgrades)
                        {
                            if (upgrade.purchasable is ScriptableEntityUpgrade scriptableUpgrade && scriptableUpgrade.upgradeIndex >= 0)
                            {
                                string itemName = $"Action_{scriptableUpgrade.upgradeBranch.ToString()}_{scriptableUpgrade.upgradeIndex}";

                                var actionRow = panelGo.gameObject.transform.Find(itemName)?.gameObject;
                                if (actionRow == null) continue;

                                visible.Add(actionRow);

                                var name = actionRow.GetChildrenWithName("Title").First().gameObject;
                                var icon = actionRow.GetChildrenWithName("Icon").First().gameObject;
                                var classGo = actionRow.GetChildrenWithName("Class").First().gameObject;
                                var costItem1 = actionRow.GetChildrenWithName("CostItem1").First().gameObject;
                                var costItem2 = actionRow.GetChildrenWithName("CostItem2").First().gameObject;
                                var tooltip = actionRow.GetChildrenWithName("Tooltip").First().gameObject;

                                var tooltipText = tooltip.GetChildrenWithName("Description").First().gameObject.GetComponent<TextMeshProUGUI>();

                                tooltip.SetActive(false);

                                Material material;

                                switch (scriptableUpgrade.upgradeBranch)
                                {
                                    case UpgradeBranch.Branch1:
                                        material = Gamesystem.Instance.references.actionButtonAMaterial;
                                        break;
                                    case UpgradeBranch.Branch2:
                                        material = Gamesystem.Instance.references.actionButtonBMaterial;
                                        break;
                                    default:
                                        throw new ArgumentOutOfRangeException();
                                }

                                var buyButton = actionRow.GetComponent<Button>();
                                var eventTrigger = actionRow.GetComponent<EventTrigger>();

                                eventTrigger.triggers.Clear();

                                EventTrigger.Entry entry = new EventTrigger.Entry();
                                entry.eventID = EventTriggerType.PointerEnter;
                                entry.callback.AddListener((data) =>
                                {
                                    tooltip.SetActive(true);
                                    scriptableUpgrade.OnHoverEnter(this);
                                });
                                eventTrigger.triggers.Add(entry);

                                entry = new EventTrigger.Entry();
                                entry.eventID = EventTriggerType.PointerExit;
                                entry.callback.AddListener((data) =>
                                {
                                    tooltip.SetActive(false);
                                    scriptableUpgrade.OnHoverEnd(this);
                                });
                                eventTrigger.triggers.Add(entry);

                                buyButton.onClick.RemoveAllListeners();

                                bool isBought = purchasedUpgrades != null ? purchasedUpgrades.Contains(upgrade.purchasable) : false;
                                bool canBeBought = purchasableUpgrades.Contains(upgrade);

                                name.GetComponent<TextMeshProUGUI>().text = scriptableUpgrade.name;
                                classGo.GetComponent<TextMeshProUGUI>().text = $"[{((int)scriptableUpgrade.upgradeIndex + 1)}]";

                                //eventTrigger.OnPointerEnter();

                                var desc = scriptableUpgrade.shortDescription;
                                if (string.IsNullOrWhiteSpace(desc)) desc = scriptableUpgrade.longDescription;

                                if (isBought)
                                {
                                    tooltipText.text = desc + System.Environment.NewLine + "(purchased)";

                                    costItem1.SetActive(false);
                                    costItem2.SetActive(false);
                                    buyButton.enabled = false;
                                    icon.GetComponent<Image>().sprite = Gamesystem.Instance.references.resourceCheckIcon;
                                }
                                else if (canBeBought)
                                {
                                    tooltipText.text = desc;

                                    var costs = upgrade.buyCosts;
                                    int index = 0;

                                    if (costs.Count == 1)
                                    {
                                        costItem1.SetActive(true);
                                        costItem2.SetActive(false);
                                    }
                                    else if(costs.Count == 2)
                                    {
                                        costItem1.SetActive(true);
                                        costItem2.SetActive(true);
                                    }
                                    else if (costs.Count == 0)
                                    {
                                        costItem1.SetActive(false);
                                        costItem2.SetActive(false);
                                    }
                                    else
                                    {
                                        throw new Exception("unsupported length count");
                                    }

                                    foreach (ItemCost cost in costs)
                                    {
                                        var costGo = actionRow.GetChildrenWithName($"CostItem{++index}").First().gameObject;

                                        if (costGo != null)
                                        {
                                            costGo.GetChildrenWithName("Ammount")[0].GetComponent<TextMeshProUGUI>().text = $"{cost.ammount}";
                                            costGo.GetChildrenWithName("Icon")[0].GetComponent<Image>().sprite = cost.resource.GetResourceIcon();
                                            costGo.SetActive(true);
                                        }
                                    }

                                    buyButton.enabled = true;
                                    buyButton.onClick.AddListener(() =>
                                    {
                                        if (BuyAndApplyUpgrade(upgrade))
                                        {
                                            //MasterAudio.PlaySoundAndForget(Gamesystem.References.buyUpgradeSoundEffect);
                                            SoundManager.PlaySound(Gamesystem.References.buyUpgradeSoundEffect);

                                            /*if (upgrade.OnApplyUpgradeCloseContextMenu())
                                            {
                                                Gamesystem.Instance.ContextMenuManager.CloseOpenObjectContextMenu();
                                            }
                                            else
                                            {
                                                //Gamesystem.Instance.ContextMenuManager.CloseOpenObjectContextMenu();
                                                FillContextMenuInfoPanel(infoPanel);
                                            }*/
                                            
                                            FillContextMenuInfoPanel(infoPanel);
                                        }
                                        else
                                        {
                                            Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough resources", false);

                                            SoundManager.PlaySound(Gamesystem.References.cannotBuildHereSoundEffect);
                                        }
                                    });

                                    switch (scriptableUpgrade.upgradeIndex)
                                    {
                                        case 0:
                                            icon.GetComponent<Image>().sprite = Gamesystem.Instance.references.resourceUpgrade1Icon;
                                            break;
                                        case 1:
                                            icon.GetComponent<Image>().sprite = Gamesystem.Instance.references.resourceUpgrade2Icon;
                                            break;
                                        case 2:
                                            icon.GetComponent<Image>().sprite = Gamesystem.Instance.references.resourceUpgrade3Icon;
                                            break;
                                        default:
                                            icon.GetComponent<Image>().sprite = Gamesystem.Instance.references.resourceUpgrade3Icon;
                                            break;
                                    }
                                }
                                else
                                {
                                    tooltipText.text = desc + System.Environment.NewLine + "(locked)";

                                    material = Gamesystem.Instance.references.actionButtonLockedMaterial;
                                    costItem1.SetActive(false);
                                    costItem2.SetActive(false);
                                    buyButton.enabled = false;
                                    icon.GetComponent<Image>().sprite = Gamesystem.Instance.references.resourceLockedIcon;
                                }

                                actionRow.GetComponent<Image>().material = material;

                                actionRow.SetActive(true);
                            }
                        }
                    }
                    
                    foreach (Transform child in panelGo.gameObject.transform)
                    {
                        if (!visible.Contains(child.gameObject))
                        {
                            child.gameObject.SetActive(false);
                        }
                    }
                }
                
            }
            else
            {
                panelGo.SetActive(false);
            }

            panelGo = infoPanel.itemActionsPanel;

            foreach (Transform child in panelGo.transform)
            {
                if(child.gameObject != Gamesystem.Instance.MapEditor.entityClickActionTemplate) GameObject.Destroy(child.gameObject);
            }

            if (GetContextMenuActions() != null)
            {
                foreach (ContextAction action in GetContextMenuActions())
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

                        //MasterAudio.PlaySoundAndForget(Gamesystem.References.contextMenuActionSoundEffect);
                        SoundManager.PlaySound(Gamesystem.References.contextMenuActionSoundEffect);

                        if (action.closeInfoWindowAfterClick)
                        {
                            Gamesystem.Instance.ContextMenuManager.CloseOpenObjectContextMenu();
                        }
                        else
                        {
                            FillContextMenuInfoPanel(infoPanel);
                        }
                    });

                    actionRow.SetActive(true);
                }
            }

            Gamesystem.Instance.ContextMenuManager.tooltipNeedsRebuild = true;
        }
        
        public virtual bool BuyAndApplyUpgrade(PurchasableWrapper upgrade, bool payCost=true)
        {
            if (payCost && !Gamesystem.Instance.MapEditor.noCostMode)
            {
                foreach (ItemCost cost in upgrade.buyCosts)
                {
                    if (!Gamesystem.Instance.Status.HasResource(cost.ammount, cost.resource))
                    {
                        return false;
                    }
                }

                foreach (ItemCost cost in upgrade.buyCosts)
                {
                    Gamesystem.Instance.Status.Pay(cost.ammount, false, cost.resource);
                }
            }

            upgrade.purchasable.Apply(this);
            return true;
        }

        public void OnContextMenuAction()
        {
            Gamesystem.Instance.ContextMenuManager.OnActionClicked();
        }

        /// <summary>
        /// list of context menu actions that can be done on this entity.
        /// </summary>
        public virtual IEnumerable<ContextAction> GetContextMenuActions()
        {
            return Enumerable.Empty<ContextAction>();
        }

        /// <summary>
        /// context menu can have dropdowns for selecting various stuff.
        /// These are the items for them. Can be null
        /// </summary>
        /// <param name="dropdownIndex">index of the dropdown (there can be more than one dropdown)</param>
        public virtual IEnumerable<DropdownItem> GetContextMenuDropdownItems(int dropdownIndex)
        {
            return null;
        }

        /// <summary>
        /// context menu can have dropdowns for selecting various stuff.
        /// This is the title of the dropdown.
        /// </summary>
        /// <param name="dropdownIndex">index of the dropdown (there can be more than one dropdown)</param>
        public virtual string GetContextMenuDropdownLabel(int dropdownIndex)
        {
            return "";
        }

        /// <summary>
        /// called when a context menu dropdown changed value
        /// </summary>
        /// <param name="dropdownIndex">index of the dropdown (there can be more than one dropdown)</param>
        /// <param name="index">index of the changed value</param>
        protected virtual void OnDropdownValueChangeIndex(int dropdownIndex, int index)
        {
            var items = GetContextMenuDropdownItems(dropdownIndex).ToList();
            OnContextMenuDropdownChange(dropdownIndex, items[index]);
        }

        /// <summary>
        /// called when a context menu dropdown changed value
        /// </summary>
        /// <param name="dropdownIndex">index of the dropdown (there can be more than one dropdown)</param>
        /// <param name="item">selected dropdown item value</param>
        public virtual void OnContextMenuDropdownChange(int dropdownIndex, DropdownItem item)
        {
            
        }

        /// <summary>
        /// Fill entity info to a dropdown panel
        /// </summary>
        private void SetupContextMenuDropdown(MapEditor.EntityClickInfoCache infoPanel, int dropdownIndex)
        {
            // ---- first dropdown (worker role)
            var dropdownItems = GetContextMenuDropdownItems(dropdownIndex);
            var dropdownGo1 = dropdownIndex == 1 ? infoPanel.dropdown1 : infoPanel.dropdown2;
            if (dropdownItems != null)
            {
                var label = dropdownIndex == 1 ? infoPanel.dropdownLabel1 : infoPanel.dropdownLabel2;
                
                label.GetComponent<TextMeshProUGUI>().text = GetContextMenuDropdownLabel(dropdownIndex);

                dropdownGo1.SetActive(true);

                var dropdown1 = dropdownGo1.GetChildrenWithName("Dropdown")[0].GetComponent<CustomDropdown>();

                dropdown1.selectedItemIndex = 0;

                dropdown1.dropdownItems = new List<CustomDropdown.Item>();

                int index = 0;
                foreach (DropdownItem dropdownItem in dropdownItems)
                {
                    dropdown1.CreateNewItem(dropdownItem.name, dropdownItem.icon ?? Gamesystem.References.genericIcon);
                    if (dropdownItem.selected)
                    {
                        dropdown1.selectedItemIndex = index;
                    }
                    index++;
                }

                dropdown1.dropdownEvent.RemoveAllListeners();
                dropdown1.dropdownEvent.AddListener(itemIndex =>
                {
                    OnDropdownValueChangeIndex(dropdownIndex, itemIndex);
                    FillContextMenuInfoPanel(infoPanel);
                });
                dropdown1.SetupDropdown();
            }
            else
            {
                dropdownGo1.SetActive(false);
            }
        }

        /// <summary>
        /// returns list of entities to be dropped when this entity dies
        /// </summary>
        public virtual List<Entity> DropOnKill()
        {
            return null;
        }

        /// <summary>
        /// list of additional debug information to display
        /// currently displayed when right clicking on entity (context menu)
        /// </summary>
        public virtual IEnumerable<string> GetAdminInfoPanel()
        {
            return Enumerable.Empty<string>();
        }

        /// <summary>
        /// get list of ALL upgrades that can be applied to this entity.
        /// Include even upgrades are already applied or do not meet conditions.
        /// To get a list of upgrades that can be applied NOW, see <see cref="CharUtils.GetAvailableUpgrades"/>
        /// </summary>
        public virtual List<PurchasableWrapper> GetAvailableUpgrades()
        {
            var settings = Gamesystem.Instance.purchasableSettings.GetSettings(this.prefabId);
            if (settings != null)
            {
                return settings.purchasables.ToList();
            }
            return null;
        }

        public virtual HashSet<Purchasable> GetUpgrades()
        {
            return null;
        }
        
        /// <summary>
        /// displays message above this entity as if the entity was saying it
        /// </summary>
        /// <param name="msg">text to display</param>
        /// <param name="lifetime">how long will the msg be displayed for</param>
        /// <param name="startTime">when will the msg appear. Can be combined with 'Time.time + some value' to display in the future</param>
        public virtual void Message(string msg, float lifetime=1f, float startTime=0f)
        {
            Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), msg, lifetime, true, startTime);
        }

        private Collider2D[] soundBuffer = new Collider2D[2048];

        /// <summary>
        /// called to emit sound by this entity, eg. gunshot or scream.
        /// </summary>
        /// <param name="intensity">intensity (in Db) of this sound</param>
        //TODO davkovat - pri auto palbe jen prvni a pak kazdy n-ty vystrel, kvuli optimalizaci vykonu
        public virtual void EmitSound(int intensity, float distance=20f)
        {
            if (intensity < 10) return;

            var count = Utils.GetObjectsAtPosition(GetPosition(), soundBuffer, distance, 1 << Utils.ENEMIES_LAYER);
            for (int i = 0; i < count; i++)
            {
                var zombie = soundBuffer[i].GetEntity() as Zombie;
                if (zombie != null && zombie.isAlive && zombie.CanHearSound())
                {
                    var dist = Utils.Dist2(zombie.GetPosition(), this.GetPosition());
                    var intensityInDistance = (int) Utils.GetSoundIntensity(intensity, dist);

                    zombie.OnHearSound(this, intensityInDistance);
                }
            }
        }

        public virtual void PlaySound(string sType)
        {
            PlaySound(sType, transform);
        }

        public virtual void PlaySound(string sType, Transform t)
        {
        }

        public virtual void PlaySound(string sType, Vector3 sourcePositionl)
        {
        }

        public virtual void PlayOnSelectedSound()
        {

        }

        public virtual bool PlayBuiltSoundRightAfterPurchasing()
        {
            return !builtByWorker;
        }

        public virtual bool PlayOnBuiltByWorkerSound()
        {
            if (!string.IsNullOrEmpty(onBuiltSound))
            {
                PlaySound(onBuiltSound);
                return true;
            }

            return false;
        }

        public virtual bool PlayOnPlacedByPlayerSound()
        {
            if (builtByWorker) return false;

            if (!string.IsNullOrEmpty(onBuiltSound))
            {
                PlaySound(onBuiltSound);
                return true;
            }

            return false;
        }

        public virtual void PlayOnProjectileHitSound(GameResource ammoType)
        {
            if (ammoType == GameResource.ImprovedArrow || ammoType == GameResource.DefaultArrow)
            {
                PlaySound(onArrowHitSound);
            }
            else if (ammoType == GameResource.ImprovedStoneBullet || ammoType == GameResource.ImprovedIronBullet || ammoType == GameResource.DefaultStoneBullet || ammoType == GameResource.DefaultIronBullet)
            {
                PlaySound(onGunHitSound);
            }
            /*else if (ammoType == GameResource.Chicken)
            {
                PlaySound(onChickenHitSound);
            }*/
        }

        /// <summary>
        /// called when player opened or closed context menu on this entity.
        /// Used to start some visual calculations or helpers.
        /// </summary>
        public virtual void OnEntityContextMenuOpen(bool opened)
        {
            this.onEntityInfoOpened = opened;

            if (!hoverSelectedCalculactorActive)
            {
                StartCoroutine(OnMouseHoverSelectedEnumerator());
            }
        }

        /// <summary>
        /// get Pathfinding's Seeker for this entity or null if entity cannot move
        /// </summary>
        /// <returns></returns>
        public virtual Seeker GetSeeker()
        {
            return null;
        }

        /// <summary>
        /// true if this entity is visible in fog of war.
        /// If this entity is a soldier of worker who 'reveals' the FoW, returns true.
        /// </summary>
        public virtual bool IsVisibleInFogOfWar()
        {
            if (fowEvents == null) return true;

            return currentlyVisibleDueToFow;
        }

        /// <summary>
        /// called when this entity enters fog of war.
        /// Used to hide the entity from player (disable SpriteRenderer, etc) 
        /// </summary>
        public virtual void OnFogOfWarEnter()
        {
            currentlyVisibleDueToFow = true;

            if (minimapBlipInstance != null)
            {
                minimapBlipInstance.SetActive(true);
            }
            
            UpdateAiWhenEnteredFow(false);
        }

        /// <summary>
        /// called when this entity exits fog of war.
        /// Used to show this entity to player (enable SpriteRenderer, etc)
        /// </summary>
        public virtual void OnFogOfWarExit()
        {
            currentlyVisibleDueToFow = false;
            
            if (minimapBlipInstance != null)
            {
                minimapBlipInstance.SetActive(false);
            }
            
            UpdateAiWhenEnteredFow(true);
        }

        /// <summary>
        /// starts a Coroutine checking if this entity is still affecting some other entities. Such as slowing them down, etc.
        /// </summary>
        protected virtual void StartCheckAffectedValidityCoroutine()
        {
            if (affectedCoroutineCheckActive) return;

            affectedCoroutineCheckActive = true;

            StartCoroutine(CheckAffectedValidityCoroutine());
        }

        private IEnumerator CheckAffectedValidityCoroutine()
        {
            var affectedList = GetAffectedList();

            if (affectedList != null)
            {
                while (affectedList.Count > 0)
                {
                    bool wait = true;
                    foreach (var entity in affectedList)
                    {
                        if (!IsStillAffectedByThis(entity))
                        {
                            ApplyAffectedBonuses(entity, false);
                            affectedList.Remove(entity);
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

        /// <summary>
        /// returns true if 'entity' is still affected by this entity - eg. is still in area when this entity slows it down, etc.
        /// </summary>
        public virtual bool IsStillAffectedByThis(Entity entity)
        {
            return false;
        }

        /// <summary>
        /// get list of entities affected by this entity
        /// </summary>
        public virtual List<Entity> GetAffectedList()
        {
            return null;
        }

        /// <summary>
        /// add 'entity' to the list of entities affected by this entity
        /// </summary>
        public virtual void AddAffected(Entity entity)
        {
        }

        /// <summary>
        /// apply 'affected' bonuses or debuffs to entity. Such as slow down, etc.
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="affected">true if entity starts being affected. False if it spots being affected.</param>
        public virtual void ApplyAffectedBonuses(Entity entity, bool affected)
        {

        }

        /// <summary>
        /// remove 'entity' from the list of entities affected by this entity
        /// </summary>
        public virtual void RemoveAffected(Entity entity)
        {
        }

        /// <summary>
        /// gets collider with settings IsTrigger=true.
        /// if this entity has no such collider, returns any other collider it has
        /// </summary>
        public virtual Collider2D GetTriggerCollider()
        {
            return triggerCollider;
        }

        /// <summary>
        /// gets collider with settings IsTrigger=false.
        /// if this entity has no such collider, returns any other collider it has
        /// </summary>
        public virtual Collider2D GetPhysicsCollider()
        {
            return physicsCollider;
        }

        /// <summary>
        /// Sets this entity as rooted in place. Such entity cannot move, it can attack though.
        /// </summary>
        public virtual void SetRooted(bool rooted, Entity affector, float until)
        {
            
        }

        /// <summary>
        /// applies damage to this entity due to collision with another entity (such as wall)
        /// </summary>
        /// <param name="collidedWith">with what this entity collider</param>
        /// <param name="collisionVelocity">velocity of collision</param>
        /// <param name="collision">position of contact</param>
        public virtual void ApplyCollisionDamage(Entity collidedWith, float collisionVelocity, Collision2D collision)
        {

        }

        /// <summary>
        /// calculates velocity of collision into damage given by thsi entity
        /// </summary>
        public virtual int GetCollisionDamage(Entity collidedWith, float collisionVelocity)
        {
            return (int) (collisionVelocity * Gamesystem.Instance.damageSettings.collisionDamageMultiplier);
        }

        public virtual bool CollisionDamageHasReuse()
        {
            return false;
        }

        public virtual string GetVelocityDamageSound()
        {
            return null;
        }

        public virtual void ApplyForce(Vector3 velocity)
        {
        }

        public virtual void ReplaceBy(Entity entity)
        {
            DeleteMe();
        }

        /// <summary>
        /// called when player intentionally destroys this entity.
        /// </summary>
        public virtual void OnPlayerDestroy()
        {
            var item = Gamesystem.Instance.MapEditor.GetBuildMenuItem(prefabId);

            if (item != null/* && builtByPlayer*/) 
            {
                var cost = item.sellItems;

                foreach (var itemCost in cost)
                {
                    Gamestatus.Instance.AddResource(itemCost.ammount, itemCost.resource, true, true);
                }
            }
        }

        /// <summary>
        /// How many zombies can attack this soldier. If more zombies are attacking this player, other zombies will ignore him.
        /// Used to prevent one soldier tanking all zombies.
        /// </summary>
        public virtual int GetMaxAttackers()
        {
            // -1 = unlimited
            return -1;
        }

        public virtual void OnDrawGizmos()
        {
        }

        public virtual void OnDrawGizmosSelected()
        {
        }

        public virtual void ReceiveCarryingEntity(Entity e)
        {

        }

        public virtual bool PlayAdditionalEffectWhenThisEntityIsHit()
        {
            return true;
        }

        /// <summary>
        /// called when this entity is restored from PoolManager
        /// </summary>
        public virtual void OnSpawned()
        {

        }

        public virtual bool IsKnownToPlayer()
        {
            return Gamesystem.Instance.FogOfWar.GetFogValue(GetPosition()) < 255;
        }

        public virtual bool CanWalkOnThisEntity()
        {
            return true;
        }

        public virtual HarvestType GetHarvestType()
        {
            return HarvestType.Unknown;
        }

        public virtual bool CanBeHarvested()
        {
            return false;
        }

        public virtual List<Entity> OnHarvestBeingHit(Worker worker)
        {
            return null;
        }

        public virtual List<Entity> OnHarvestedPickup(Worker worker)
        {
            return null;
        }

        public virtual float GetHarvestDuration()
        {
            return 0;
        }

        public virtual void DespawnAttachedPooledObjects()
        {
            foreach (Projectile projectile in this.GetComponentsInChildren<Projectile>())
            {
                projectile.DeleteMe();
            }

            foreach (Transform child in this.transform)
            {
                if (child.gameObject.GetProjectile() is Projectile proj)
                {
                    proj.DeleteMe();
                }
            }
        }

        public bool CanBeInsideWalls()
        {
            return hasColliderWithWallsDisabled;
        }

        public virtual void SetDrawnBy(long? entityId)
        {
            this.drawnById = entityId;

            if (this.drawnById.HasValue)
            {
                ToggleColliderWithWalls(false);
            }
            else
            {
                ToggleColliderWithWalls(true);
            }
        }

        public virtual float GetVisualScale()
        {
            return transform.localScale.x;
        }

        public virtual void SetVisualScale(float scale)
        {

        }

        public virtual void SetVisible(bool b)
        {

        }
        
        public virtual void ToggleColliderWithWalls(bool enable)
        {
            foreach (Collider2D child in GetComponentsInChildren<Collider2D>())
            {
                if (child.gameObject.layer == Utils.COLLIDER_WITH_WALLS_LAYER)
                {
                    child.enabled = enable;
                    hasColliderWithWallsDisabled = !enable;
                }
            }
        }

        protected void RunDelayedStart()
        {
            StartCoroutine(DelayedStartCoroutine());
        }

        protected IEnumerator DelayedStartCoroutine()
        {
            yield return null;
            DelayedStart();
        }

        protected virtual void DelayedStart()
        {
            
        }

        /// <summary>
        /// starts a coroutine that effeciently refreshes informations shown due to entity being mouse hovered by player
        /// </summary>
        protected IEnumerator OnMouseHoverSelectedEnumerator()
        {
            hoverSelectedCalculactorActive = true;
            while (onHoverSelected || onEntityInfoOpened || IsSelectedByPlayer)
            {
                yield return OnHoverSelectedTick();

                yield return GetHoverSelectorLoopWaiter();
            }

            OnHoverSelectedStop();
            hoverSelectedCalculactorActive = false;

            RemoveLines();
        }

        readonly WaitForSeconds hoverSelectorWaiter = new WaitForSeconds(Constants.hoverSelectorTickInterval);

        protected virtual YieldInstruction GetHoverSelectorLoopWaiter()
        {
            return hoverSelectorWaiter;
        }

        protected virtual void OnHoverSelectedStop()
        {

        }

        protected virtual IEnumerator OnHoverSelectedTick()
        {
            return null;
        }

        public virtual EntityEffects GetEffects()
        {
            if (effects == null)
            {
                effects = new EntityEffects();
            }

            return effects;
        }

        public virtual float GetAttackAccuracy()
        {
            return 1f;
        }

        public virtual void StartAiming(PlayerAiming aiming, Action<AimingCallbackType> aimingCallback, Vector2[] polygonAimingPoints=null)
        {
            if (this.aiming != null) return;

            this.aiming = aiming;
            this.aimingState = new PlayerAimingState()
            {
                callback = aimingCallback,
                id = Guid.NewGuid().ToString(),
                polygonPositions = polygonAimingPoints
            };

            StartCoroutine(AimingCoroutine());
        }

        public virtual void StopAiming()
        {
            if (aiming != null)
            {
                aiming.OnCancel(this);
                aiming = null;
            }
        }

        protected virtual IEnumerator AimingCoroutine()
        {
            while (aiming != null)
            {
                yield return aiming.AimingTick(this);

                if (aimingState.abort)
                {
                    aiming = null;
                    aimingState = default;
                    yield break;
                }
            }
        }
        
        protected void NotifyNearbyEntities(int mask)
        {
            var buffer = new Collider2D[4096];
            int count = Utils.GetObjectsAtPosition(GetPosition(), buffer, 20f, mask);
            for (int i = 0; i < count; i++)
            {
                var collider = buffer[i];
                if (collider.gameObject != null)
                {
                    var entity = collider.gameObject.GetEntity();
                    if (entity != null)
                    {
                        entity.NotifyNearbyStructureChanged(this);
                    }
                }
            }
        }

        public void UpdateHealthBar()
        {
            if (healthBar != null)
            {
                bool doRecalc = healthBar.value != hp || healthBar.maxValue != maxHp;
                
                healthBar.value = hp;
                healthBar.maxValue = maxHp;

                healthBar.show = hp < maxHp;

                if (doRecalc)
                {
                    statusbar.Recalculate(healthBar);
                }
            }
        }
        
        /// <summary>
        /// removes a line renderer from rendering
        /// </summary>
        public virtual void RemoveLine(LineRenderer line)
        {
            lineRenderers.Remove(line);
            Destroy(line.gameObject);

            if (lineRenderers.Count == 0) lineRenderers = null;
        }

        /// <summary>
        /// creates a visual line renderer for this character.
        /// Lines can be used to visualize movement, work, guard targets of entity.
        /// </summary>
        /// <param name="pointsFunc">function to return points that will create this line (can be more than 2)</param>
        /// <param name="style">visual style of the line</param>
        /// <returns></returns>
        //TODO add func to create vector and then update position in Update()
        public virtual LineRenderer AddLine(Func<Vector3[]> pointsFunc, LineStyle style)
        {
            if (lineRenderers == null) lineRenderers = new Dictionary<LineRenderer, Func<Vector3[]>>();

            var go = Instantiate(Gamesystem.References.lineDefault, this.gameObject.transform);

            var points = pointsFunc();

            var line = go.GetComponent<LineRenderer>();
            line.positionCount = points.Length;
            line.SetPositions(points);
            lineRenderers.Add(line, pointsFunc);

            switch (style)
            {
                case LineStyle.Basic:
                {
                    /*line.materials = new[] {Gamesystem.Instance.lineMaterial};
                    line.numCornerVertices = 8;
                    line.textureMode = LineTextureMode.Tile;
                    line.startWidth = 0.5f;
                    line.endWidth = 0.5f;
                    line.startColor = new Color(0, 14, 36, 200);
                    line.endColor = new Color(0, 14, 36, 200);
                    line.shadowCastingMode = ShadowCastingMode.Off;
                    line.allowOcclusionWhenDynamic = false;
                    line.lightProbeUsage = LightProbeUsage.Off;
                    line.reflectionProbeUsage = ReflectionProbeUsage.Off;
                    line.shadowBias = 0;*/
                    break;
                }
                case LineStyle.Dashed:
                {
                    break;
                }
            }

            return line;
        }

        /// <summary>
        /// remove all created line renderers
        /// </summary>
        public virtual void RemoveLines()
        {
            if (lineRenderers == null) return;

            foreach (var kp in lineRenderers)
            {
                Destroy(kp.Key.gameObject);
            }

            lineRenderers.Clear();
            lineRenderers = null;
        }

        public virtual Func<Vector3, Vector3, List<Vector3Int>> GetPlaceholderVisualiseTilesArea()
        {
            return null;
        }

        public virtual Color? GetPlaceholderVisualiseTilesColor()
        {
            return null;
        }

        public virtual Func<Vector3, Vector3, List<Action>> GetPlaceholderVisualiseShapesDraws()
        {
            return null;
        }

        public virtual void OnPlayerDoubleClick()
        {

        }

        public void ActivateRigidBody(bool continous)
        {
            if (rb != null)
            {
                rb.WakeUp();
                
                if (continous && rb.collisionDetectionMode == CollisionDetectionMode2D.Continuous)
                {
                    return;
                }

                if (!continous && rb.collisionDetectionMode == CollisionDetectionMode2D.Discrete)
                {
                    return;
                }

                if (temporarilyChangingRigidBodyType) return;

                temporarilyChangingRigidBodyType = true;

                rb.collisionDetectionMode = continous ? CollisionDetectionMode2D.Continuous : CollisionDetectionMode2D.Discrete;

                StartCoroutine(ScheduleRigidBodyChange(!continous));
            }
        }

        public void SetPushedByTrap()
        {
            pushedByTrapTime = Time.time;
        }

        private WaitForSeconds twoSecondWaiter = new WaitForSeconds(2f);
        private bool temporarilyChangingRigidBodyType = false;

        private IEnumerator ScheduleRigidBodyChange(bool continous)
        {
            yield return twoSecondWaiter;

            rb.collisionDetectionMode = continous ? CollisionDetectionMode2D.Continuous : CollisionDetectionMode2D.Discrete;

            temporarilyChangingRigidBodyType = false;
        }

        protected IEnumerator RunNextFrame(Action a)
        {
            yield return null;

            a();
        }

        public virtual bool CanBurn()
        {
            return false;
        }

        public virtual bool HasSpawnWaypoint()
        {
            return false;
        }

        public virtual Vector3? GetSpawnWaypoint()
        {
            return null;
        }

        public virtual void SetSpawnWaypoint(Vector3? waypoint)
        {
            
        }

        /// <summary>
        /// called when this entity is despawned and moved back to PoolManager
        /// </summary>
        public virtual void OnDespawned()
        {
        }

        public virtual void UpdateWhilePlayerSelected()
        {

        }

        public virtual bool WhenBuiltOnWallOccupiesFullWall()
        {
            return false;
        }

        public virtual bool CanReceiveGlobalUpgrade()
        {
            return true;
        }
        
        public virtual bool CanCastActiveSkill(Skill skill)
        {
            return false;
        }

        private string savePrefabId;
        public string GetSavePrefabId()
        {
            // can this be used for save/load?
            return savePrefabId;
        }

        public void SetSavePrefabId(string id)
        {
            savePrefabId = id;
        }

        public virtual bool EditorCheckCanExistHere(params GameObject[] ignore)
        {
            return true;
        }

        public virtual void NotifyNearbyStructureChanged(Entity e)
        {
            
        }

        public virtual Queues GetAiQueue()
        {
            return Queues.HighPriorityAi;
        }
        
        public virtual void OnSeenByEnemy(Entity seenBy)
        {
            
        }

        public virtual void UpdateAiWhenEnteredFow(bool insideFow)
        {
            
        }

        public virtual bool IsAiFullyEnabled() => true;

        /// <summary>
        /// save references to objects to store it to save file
        /// </summary>
        public virtual void SaveReferences()
        {
        }

        /// <summary>
        /// restores references to objects to restore after from save file
        /// </summary>
        public virtual void RestoreReferences()
        {
        }

        public abstract void RegisterObject(GameObject prefab);
        public abstract void UnregisterObject();

        public virtual void OnEntityCreated() {}
        public virtual void OnEntityDestroyed() {}
    }
}
