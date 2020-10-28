using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Data;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Data.Ai.Modules.Traps;
using Assets.Scenes.Scripts.Data.Upgrades.ArrowTraps;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Projectiles;
using Assets.Scenes.Scripts.Mono.Entities.Traps.PushTrapUtils;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class PushTrap : ReloadingTrap, ICanFire
    {
        [JsonProperty]public float updateInterval = 0.5f;

        public PushTrapHandle handle;
        public bool fired = false;
        public float shootDuration = .5f;
        public float shootSpeed = .5f;

        protected float minReloadTime;

        private Vector3 retractedPosition;
        private float retractedRotation;

        private bool isShootingForward = false;
        private bool isRetracting = false;

        private float status = 0f;

        public GameObject arrow;

        public PushTrap()
        {
            
        }

        public override void Awake()
        {
            base.Awake();

            Initialize();
            fired = false;

            handle = GetComponentInChildren<PushTrapHandle>();
        }

        private void Initialize()
        {
            Ai = new BaseAi(this, 0f);
            Ai.Modules = new List<AiModule>();
            //Ai.Modules.Add(new FireInIntervalModule(updateInterval));
            //Ai.Modules.Add(new TriggerResetModule(updateInterval));
        }

        public override void StartReloading(float workerReloadTrapSpeedMul)
        {
            base.StartReloading(workerReloadTrapSpeedMul);

            isRetracting = true;
        }

        public override void Reload(bool sendMsg)
        {
            base.Reload(sendMsg);

            fired = false;
        }

        public override void Update()
        {
            base.Update();

            if (IsTriggered && isAlive)
            {
                if (CanFire(Vector3.zero))
                {
                    Fire(Vector3.zero);
                }
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (isShootingForward || isRetracting)
            {
                if (isShootingForward)
                {
                    if (handle.rb.velocity.sqrMagnitude < .01f)
                    {
                        handle.SwitchCollider(false);
                    }

                    if (status < 1)
                    {
                        status += Time.deltaTime / shootDuration;
                    }
                    else
                    {
                        status = 1f;
                        isShootingForward = false;

                        handle.SwitchCollider(false);

                        retractedPosition = handle.rb.position;
                        retractedRotation = handle.rb.rotation;
                    }
                }

                if (isRetracting && isReloading)
                {
                    handle.rb.SetRotation(Mathf.Lerp(handle.handleDefaultRot, retractedRotation, status));
                    handle.rb.position = (Vector3.Lerp(handle.handleDefaultPos, retractedPosition, status));

                    if (status > 0)
                    {
                        status -= Time.deltaTime / reloadTrapSpeed;
                    }
                    else
                    {
                        status = 0;
                        isRetracting = false;
                    }
                }
            }
        }

        public override List<Vector3Int> GetDefaultTriggerTiles()
        {
            var tilemap = Gamesystem.Instance.StructuresTilemap;

            var heading = Utils.GetHeading(GetTransform());

            var tileHeading = TilemapUtils.Cast(heading);
            var tilePos = tilemap.WorldToCell(GetPosition());

            var firstTile = tilePos + tileHeading;

            return new List<Vector3Int>() {firstTile};
        }

        public override bool CanReload()
        {
            return fired && minReloadTime < Time.time;
        }

        public void Fire(Vector3 target)
        {
            var tilemap = Gamesystem.Instance.StructuresTilemap;

            isShootingForward = true;

            minReloadTime = Time.time + 1f;

            var heading = GetForwardVector(0);

            handle.rb.velocity = heading * shootSpeed;

            handle.SwitchCollider(true);

            fired = true;
        }

        public void Fire(GameObject target)
        {
            throw new NotImplementedException();
        }

        public bool CanFire(Vector3 target)
        {
            return isAlive && !fired;
        }

        public bool CanFire(GameObject target)
        {
            throw new NotImplementedException();
        }

        private static readonly List<Upgrade> availableUpgrades = new List<Upgrade>()
        {
        };

        public override List<Upgrade> GetAvailableUpgrades()
        {
            return availableUpgrades;
        }

        public override IEnumerable<ContextAction> GetContextActions()
        {
            return base.GetContextActions().Union(
                new List<ContextAction>()
                {
                    new ContextAction
                    {
                        Label = "Rotate left",
                        Action = (e) =>
                        {
                            transform.Rotate(0, 0, 90);
                            Refresh();
                        },
                        IconPath = "Sprites/Icons/RotateLeft"
                    },
                    new ContextAction
                    {
                        Label = "Rotate right",
                        Action = (e) =>
                        {
                            transform.Rotate(0, 0, 90);
                            Refresh();
                        },
                        IconPath = "Sprites/Icons/RotateRight"
                    }
                });
        }

        public override string GetInfoPanelTitle()
        {
            return $"Push Trap";
        }

        public override string GetInfoPanelBriefDescription()
        {
            return "TODO.";
        }

        public override string GetInfoPanelStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"HP: {hp} / {maxHp}");
            sb.AppendLine($"Reloaded: {(fired ? "yes" : "no")}");

            return sb.ToString();
        }

        public override Entity GetAttackThisEntity()
        {
            return this.parentEntity?.GetEntity() ?? this;
        }

        public void OnHandleTriggerCollision(Collider2D collider)
        {
            if (!isShootingForward)
            {
                return;
            }

            /*var heading = Utils.GetHeading(GetTransform());

            var character = collider.gameObject.GetCharacter();
            if (character != null && character.isAlive && character.rb != null)
            {
                if (character.rb != null)
                {
                    character.rb.velocity = heading * 10f / character.size;
                }
            }*/
        }

        public void OnHandlePhysicsCollision(Collision2D collision)
        {
            var character = collision.collider.gameObject.GetCharacter();
            if (character != null && character.isAlive && collision.relativeVelocity.sqrMagnitude > 4)
            {
                character.SetMovementBlockedUntil(Time.time + .5f);
            }
        }
    }
}
