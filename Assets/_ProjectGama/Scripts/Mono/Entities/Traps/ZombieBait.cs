using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat;
using Assets._ProjectGama.Scripts.Mono.Movement.ZP;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using Shapes;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    /// <summary>
    /// Special trap which does one thing - attracts nearby zombies to attack it.
    /// TODO create variants that attract certain types of zombies
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class ZombieBait : Character
    {
        public List<PrefabIds> attractedMonsters = new List<PrefabIds>();

        public ZombieClass zombieClass = ZombieClass.Zombie;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("How often this bait sends pulses to enemies around to attract them to attack this bait.")]
        public float baitSendInterval = 5f;

        public float baitSendIntervalLongRange = 10f;

        public float wanderToTrapDistancePerSecond = 0.064f;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Random number added or substracted to the send interval.")]
        public float baitSendIntervalRandom = 1f;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("How much aggression is given to the enemies.")]
        public int aggroGenerated = 10;
        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Enemies within this range will have aggression towards this bait.")]
        public float innerRange = 15;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("Enemies within this range will slowly move towards this bait.")]
        public float outerRange = 50;

        [JsonProperty][FoldoutGroup("Trap")][Tooltip("If false, this trap is disabled and not generating hate.")]
        public bool generateHate = true;

        public override void Awake()
        {
            base.Awake();

            combat = new NoCombat(this);
        }

        public override void Start()
        {
            base.Start();

            StartCoroutine(SignalAggressionInnerRange());
            StartCoroutine(SignalAggressionOuterRange());

        }

        private Collider2D[] buffer = new Collider2D[1024];

        /// <summary>
        /// coroutine that periodically gives aggression towards this trap to zombies within some range
        /// </summary>
        private IEnumerator SignalAggressionInnerRange()
        {
            yield return new WaitForSeconds(1f);

            while (isAlive)
            {
                var node = Utils.GetNodeAtPos(GetPosition());
                var aggroIfPathExists = aggroGenerated;
                var aggroIfPathNotExists = (int) (aggroGenerated * 0.9f);

                var nearbyCount = Utils.GetObjectsAtPosition(GetPosition(), buffer, innerRange, 1 << Utils.ENEMIES_LAYER);
                for (int i = 0; i < nearbyCount; i++)
                {
                    var collider = buffer[i];

                    var zombie = collider.gameObject.GetZombie();
                    if (zombie != null && zombie.isAlive && (attractedMonsters == null || attractedMonsters.Contains(zombie.prefabId)))
                    {
                        if (Utils.PathExists(zombie.GetPosition(), node))
                        {
                            zombie.AddAggression(this, aggroIfPathExists, aggroIfPathExists, aggroIfPathExists);
                        }
                        else
                        {
                            zombie.AddAggression(this, aggroIfPathNotExists, aggroIfPathNotExists, aggroIfPathNotExists);
                        }
                    }
                }

                yield return new WaitForSeconds(baitSendInterval + Random.Range(-baitSendIntervalRandom, baitSendIntervalRandom));
            }
        }

        private IEnumerator SignalAggressionOuterRange()
        {
            yield return new WaitForSeconds(1f);

            while (isAlive && outerRange > 0)
            {
                var nearbyCount = Utils.GetObjectsAtPosition(GetPosition(), buffer, outerRange, 1 << Utils.ENEMIES_LAYER);
                for (int i = 0; i < nearbyCount; i++)
                {
                    var collider = buffer[i];

                    var zombie = collider.gameObject.GetZombie();
                    if (zombie != null && zombie.isAlive)
                    {
                        zombie.randomWanderTarget = this.GetPosition();
                        zombie.SetRandomWanderDistanceDecreasePerSecond(wanderToTrapDistancePerSecond);
                    }
                }

                yield return new WaitForSeconds(baitSendInterval + Random.Range(-baitSendIntervalRandom, baitSendIntervalRandom));
            }
        }

        public override void Update()
        {
            base.Update();
        }

        public override IEnumerable<ContextAction> GetContextMenuActions()
        {
            return base.GetContextMenuActions().Union(
                new List<ContextAction>()
                {
                    new ContextAction
                    {
                        Label = this.generateHate ? "Disable" : "Enable",
                        Action = (e) =>
                        {
                            this.generateHate = !this.generateHate;
                        },
                        Icon = Gamesystem.References.enableDisableIcon
                    },
                });
        }

        public override void RegisterObject(GameObject prefab)
        {
            GameobjectHolder.Instance.AddGenericObject(this);
        }

        public override void UnregisterObject()
        {
            GameobjectHolder.Instance.RemoveGenericObject(this);
        }

        public override string GetEntityUiTitle()
        {
            switch (prefabId)
            {
                case PrefabIds.SkeletonBait:
                    return $"Skeleton Bait";
                case PrefabIds.WerewolfBait:
                    return $"Werewolf Bait";
                case PrefabIds.Zombiebait:
                    return $"Zombie Bait";

            }
            return $"Zombie Bait";
        }

        public override string GetUiBriefDescription()
        {
            return "Special object which attracts monsters to attack it.";
        }

        private float nextUpdateTime = 0;
        private bool lookingForPath = false;

        public override void UpdateWhilePlayerSelected()
        {
            if (nextUpdateTime < Time.time && !lookingForPath)
            {
                /*var prefab = Gamesystem.Instance.zombiePrefab;

                var entity = prefab.GetComponentInChildren<Entity>();

                if (entity != null) entity.isBuildingPlaceholder = true;
                var newPlaceholder = Gamesystem.CreateObject(prefab, false);
                if (entity != null) entity.isBuildingPlaceholder = false;

                var seeker = newPlaceholder.GetComponent<Seeker>();*/

                var seeker = this.GetComponent<Seeker>();

                nextUpdateTime = Time.time + .5f;
                var mousePosition = Utils.GetMousePosition();

                lookingForPath = true;

                ZombieTraversalProvider.idToBreak = GetEntityId();

                StartCoroutine(Utils.FindEnemyInfoPath(this, seeker, mousePosition, GetPosition(), path =>
                {
                    var rc = this.GetComponent<RaycastModifier>();
                    if(rc != null) rc.Apply(path);

                    lookingForPath = false;
                    PolylinePath polylinePath = new PolylinePath();
                    polylinePath.AddPoints(path.vectorPath);

                    ShapesDrawer.Draw(() => Shapes.Draw.Polyline(polylinePath, Color.gray), 1f, this.gameObject, false, NotificationConstants.VisualiseZombieBaitPath.ToString());
                    ShapesDrawer.Draw(() => Shapes.Draw.Text(this.gameObject.transform.position + Vector3.up, "L: " + path.GetTotalLength() + " C: " + path.GetTotalCost(), 2f, Draw.Font, Color.white), 1f, this.gameObject, false, NotificationConstants.VisualiseZombiebaitPathLength.ToString());
                }));

                //Destroy(newPlaceholder);
            }
        }

        protected override YieldInstruction GetHoverSelectorLoopWaiter()
        {
            return null;
        }

        public override Func<Vector3, Vector3, List<Action>> GetPlaceholderVisualiseShapesDraws()
        {
            return (placeholderPos, placeholderHeading) =>
            {
                Action action = () => Shapes.Draw.RingDashed(placeholderPos, Quaternion.Euler(0, 0, Time.time % 360), innerRange, Color.gray);
                Action action2 = () => Shapes.Draw.RingDashed(placeholderPos, Quaternion.Euler(0, 0, Time.time % 360), outerRange, Color.gray);

                return new List<Action>() { action, action2 };
            };
        }

        protected override IEnumerator OnHoverSelectedTick()
        {
            //if (IsSelectedByPlayer || onEntityInfoOpened)
            {
                var pos = GetPosition();

                ShapesDrawer.Draw(() => Shapes.Draw.RingDashed(pos, Quaternion.Euler(0, 0, Time.time % 360), innerRange, Color.gray),  0.1f, this.gameObject, false, NotificationConstants.VisualiseZombieBait.ToString());
                ShapesDrawer.Draw(() => Shapes.Draw.RingDashed(pos, Quaternion.Euler(0, 0, Time.time % 360), outerRange, Color.gray),  0.1f, this.gameObject, false, NotificationConstants.VisualiseZombieBait.ToString());
            }

            return null;
        }

        public override bool IsClaimingPath()
        {
            return true;
        }

        protected override void OnHoverSelectedStop()
        {
            ShapesDrawer.Remove(NotificationConstants.VisualiseZombieBait.ToString(), false);
            ShapesDrawer.Remove(NotificationConstants.VisualiseZombieBaitPath.ToString(), false);
        }
    }
}
