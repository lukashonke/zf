using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Environment;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;
using UnityEngine.Tilemaps;
using Tree = Assets.Scenes.Scripts.Mono.Entities.Environment.Tree;

namespace Assets.Scenes.Scripts.Mono.Entities
{
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class Entity : MonoBehaviour
    {
        [JsonProperty][HideInInspector] public int prefabId;

        protected long entityId = 0;

        protected GameObject parentEntity;
        protected Rigidbody2D rb;
        protected Collider2D collider;
        protected Healthbar healthbar;

        [Header("Entity settings")]
        [JsonProperty] public Team team;
        [JsonProperty] public int hp;
        [JsonProperty] public int maxHp;
        [JsonProperty][HideInInspector] public int corpseHp = 50;
        [JsonProperty][HideInInspector] public bool isAlive;
        [JsonProperty] public float size = 1;

        [ES3NonSerializable][JsonIgnore][HideInInspector] public HashSet<Entity> attackers = new HashSet<Entity>();

        [ES3NonSerializable][JsonIgnore][HideInInspector] public bool isPlaceholder = false;

        protected Vector3? rotationTarget;

        [JsonProperty][HideInInspector] public bool isRegistered = false;

        [HideInInspector]public Entity carriedBy = null;
        [JsonProperty][HideInInspector] public long carriedById;

        public Entity()
        {
            
        }

        public virtual void SaveReferences()
        {
            if (carriedBy != null)
            {
                carriedById = carriedBy.GetSavedEntityId();
            }
        }

        public virtual void RestoreReferences()
        {
            if (carriedById > 0)
            {
                carriedBy = Gamesystem.Instance.GetEntityById(carriedById);
            }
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

            // this is required for objects that were created by the Scene editor
            if (!isRegistered && CanRegisterObject())
            {
                RegisterObject(null);
                isRegistered = true;
            }

            rb = GetComponent<Rigidbody2D>();

            collider = GetComponents<Collider2D>().SingleOrDefault(t => t.isTrigger);
            if (collider == null)
            {
                collider = GetComponent<Collider2D>();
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
                healthbar.curHealth = hp;
                healthbar.maxHealth = maxHp;
            }

            //if (isPlaceholder)
            {
                if (Gamesystem.Instance.MapEditor.isNight)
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
            catch (Exception e)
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

        public Vector3 GetBoundsPosition(Vector2 from, bool extendedCollider=false)
        {
            if (collider == null) return GetPosition();

            if (extendedCollider && HasBoundsBox())
            {
                return GetBoundsBox().ClosestPoint(from);
            }
            else
            {
                return collider.ClosestPoint(from);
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

        public virtual void ReceiveDamage(int damage, Entity dealer, bool dealCorpseDamage)
        {
            if (isAlive)
            {
                hp -= damage;

                if (healthbar != null)
                {
                    healthbar.curHealth = hp;
                }

                if (hp <= 0)
                {
                    isAlive = false;
                    OnDie(dealer);

                    if (dealer != null)
                    {

                        dealer.OnKill(this);
                    }
                }
            }
            else if(dealCorpseDamage)
            {
                corpseHp -= damage;

                if (corpseHp <= 0)
                {
                    DeleteMe();
                }
            }
        }

        public virtual void OnDie(Entity killer)
        {

        }

        public Vector3 GetForwardVector()
        {
            return Utils.GetHeading(this.transform);
        }

        public Vector3 GetForwardVector(int angle)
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

        public virtual void DrawContextMenuActions()
        {
            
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

        public virtual void DeleteMe(bool destroyGameobject=true)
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

            if (destroyGameobject)
            {
                GameObject.Destroy(this.gameObject);
            }

            CancelInvoke();
        }

        private bool isSelected;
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

        private Material previousMaterial;

        public virtual void OnSelected(bool selected)
        {
            //gameObject.GetComponent<SpriteRenderer>().color = selected ? Color.blue : Color.white;

            var renderer = GetComponent<SpriteRenderer>();

            if (selected)
            {
                previousMaterial = renderer.material;
                renderer.material = Gamesystem.Instance.selectedMaterial;
            }
            else
            {
                renderer.material = previousMaterial;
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
            return !isPlaceholder;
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

        public virtual string GetInfoPanelTitle()
        {
            return null;
        }

        public virtual string GetInfoPanelDescription()
        {
            return null;
        }

        public virtual void Message(string msg, float lifetime=1f)
        {
            Gamesystem.Instance.GamespaceCanvas.AddMessage(GetPosition(), msg, lifetime);
        }

        public virtual void EmitSound(int range, int aggro)
        {
            var colliders = Utils.GetObjectsAtPosition(GetPosition(), range);

            foreach (Collider2D collider1 in colliders)
            {
                var entity = collider1.GetEntity() as Character;

                if (entity != null && !IsFriendly(entity))
                {
                    var res = entity.AddAggression(this, aggro, aggro);
                    if (res == 1)
                    {
                        entity.Message("uaaaa!", 1f);
                    }
                }
            }
        }

        public abstract void RegisterObject(GameObject prefab);
        public abstract void UnregisterObject();
    }
}
