using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _ProjectGama.Scripts.Common;
using _ProjectGama.Scripts.Data.Effects.BuffEffects;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Data.Ai;
using Assets._ProjectGama.Scripts.Data.Ai.Modules;
using Assets._ProjectGama.Scripts.Data.Upgrades.PushTrap;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps.PushTrapUtils;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    [JsonObject(MemberSerialization.OptIn)]
    public class PushTrap : ReloadingTrap, ICanFire
    {
        [FoldoutGroup("References")][Tooltip("Handle which physically pushes enemies away.")]
        public PushTrapHandle handle;

        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")] public string shotSound;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("If true, this trap was activated and to use it again, it needs to be reloaded.")]
        public bool fired = false;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("TODO -- ?? How long does it take for this trap to fully retract - fire.")]
        public float shootDuration = .5f;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("TODO")][Upgradable]
        public float shootSpeed = .5f;

        private float minReloadTime;

        private Vector3 retractedPosition;
        private float retractedRotation;

        private bool isShootingForward = false;
        private bool isRetracting = false;

        private float status = 0f;

        [Upgradable]
        public bool enableStunEffect;
        
        public StunEffect stunEffect;

        [Upgradable]
        public int dealDamageOnContact = 0;
        public bool dealDamageOnTriggerCollider = false;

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

        public override void StartReloading(float reloadDuration)
        {
            base.StartReloading(reloadDuration);

            isRetracting = true;
        }

        public override void Reload(bool sendMsg)
        {
            base.Reload(sendMsg);

            fired = false;
        }

        public override void DoUpdate()
        {
            base.DoUpdate();

            if (IsTriggered && isAlive)
            {
                if (CanFire(Vector3.zero))
                {
                    Fire(Vector3.zero, null);
                }
            }
        }

        public override void DoFixedUpdate()
        {
            base.DoFixedUpdate();

            if (isShootingForward || isRetracting)
            {
                if (isShootingForward)
                {
                    if (handle.rb.linearVelocity.sqrMagnitude < .01f)
                    {
                        handle.SwitchCollider(false);
                    }

                    if (status < 1)
                    {
                        status += Time.fixedDeltaTime / shootDuration;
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
                else if (isRetracting && isReloading)
                {
                    handle.rb.SetRotation(Mathf.Lerp(handle.handleDefaultRot, retractedRotation, status));
                    handle.rb.position = (Vector3.Lerp(handle.handleDefaultPos, retractedPosition, status));

                    if (status > 0)
                    {
                        status -= Time.fixedDeltaTime / (GetTrapReloadSpeed() * 0.8f);
                    }
                    else
                    {
                        status = 0;
                        isRetracting = false;
                    }
                }
            }
            else
            {
                if (handle.collider.enabled)
                {
                    handle.SwitchCollider(false);
                }
            }
        }

        public override Func<Vector3, Vector3, List<Vector3Int>> GetDefaultTriggerTilesFunc()
        {
            return (trapPosition, heading) =>
            {
                var tilemap = Gamesystem.Instance.StructuresTilemap;

                var tileHeading = TilemapUtils.Cast(heading);
                var trapPos = tilemap.WorldToCell(trapPosition);

                var firstTile = trapPos + tileHeading;

                if (Utils.CanBuildTrapTrigger(firstTile, trapPos, -1))
                {
                    return new List<Vector3Int>() { firstTile };
                }
                else
                {
                    return new List<Vector3Int>();
                }
            };
        }

        public override bool CanReload()
        {
            return fired && minReloadTime < Time.time;
        }

        public void Fire(Vector3 target, Entity targetEntity)
        {
            PlaySound(shotSound);

            dealtDamagesPerFire = 0;

            isShootingForward = true;

            minReloadTime = Time.time + 1f;

            var heading = GetForwardVector(0);

            handle.rb.linearVelocity = heading * shootSpeed;

            handle.SwitchCollider(true);

            fired = true;
            
            if (fired)
            {
                SetUnloaded();
            }
        }

        public bool CanFire(Vector3 target)
        {
            return isAlive && !fired;
        }

        public override IEnumerable<ContextAction> GetContextMenuActions()
        {
            return base.GetContextMenuActions().Union(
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
                        Icon = Gamesystem.References.rotateLeftIcon
                    },
                    new ContextAction
                    {
                        Label = "Rotate right",
                        Action = (e) =>
                        {
                            transform.Rotate(0, 0, 90);
                            Refresh();
                        },
                        Icon = Gamesystem.References.rotateRightIcon
                    }
                });
        }

        public override string GetUiStatsDescription()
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

            if (dealDamageOnTriggerCollider && collider.gameObject.GetCharacter() is Character character && character.isAlive && !character.IsFriendly(this))
            {
                DealDamage(character, character.GetPosition());
            }

            //OnCollision(null, collider);

            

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
            OnCollision(collision, collision.collider);
        }

        public void OnCollision(Collision2D collision, Collider2D collider)
        {
            var character = collision.collider.gameObject.GetCharacter();
            if (character != null && character.isAlive && collision.relativeVelocity.sqrMagnitude > 4 && !IsFriendly(character))
            {
                character.SetMovementBlockedUntil(Time.time + .5f);

                character.ActivateRigidBody(true);

                character.SetPushedByTrap();

                if (stunEffect != null && enableStunEffect && stunEffect.duration > 0)
                {
                    character.GetEffects().AddEffect(character, stunEffect);
                }

                DealDamage(character, collision.GetContact(0).point);
            }
        }

        public override int GetCollisionDamage(Entity collidedWith, float collisionVelocity)
        {
            return 0;
            /*if (collidedWith.rb != null)
            {
                // push trap can deal collision damage only if target is already being pushed
                // otherwise push trap would deal damage even to pushed enemies
                if (collidedWith.rb.velocity.magnitude <= 1)
                {
                    return 0;
                }
            }*/
            
            //return base.GetCollisionDamage(collidedWith, collisionVelocity);
        }

        private int dealtDamagesPerFire = 0;

        public float damageMulPerEveryHit = -0.2f;

        private void DealDamage(Character character, Vector3 position)
        {
            if (dealDamageOnContact > 0)
            {
                int damage = (int) (dealDamageOnContact * (1 + dealtDamagesPerFire * damageMulPerEveryHit));
                if (damage > 0)
                {
                    
                    Utils.CalculateFinalDamage(ref damage, false, attackType, character, this);
                    character.ReceiveDamage(damage, this, false, position, attackType);

                    dealtDamagesPerFire++;
                }
            }
        }
    }
}
