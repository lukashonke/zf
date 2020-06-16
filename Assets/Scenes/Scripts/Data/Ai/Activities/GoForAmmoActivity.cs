using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Activities
{
    [JsonObject(MemberSerialization.OptIn)]
    public class GoForAmmoActivity : Activity
    {
        [JsonProperty] public long targetAmmoboxId;
        public AmmoBox targetAmmobox { get; private set; }

        private bool lookingForAmmoboxes = false;
        private bool foundAmmobox = false;
        private bool isFetchingAmmo = false;

        public override bool OnStart(Character character)
        {
            return true;
        }

        public override void OnRelease(Character character)
        {
            
        }

        public override bool CanUpdate(Character character)
        {
            return true;
        }

        public override bool CanTerminate(Character player)
        {
            var soldier = (Soldier) player;

            if (foundAmmobox && (targetAmmobox == null || !targetAmmobox.isAlive))
            {
                return true;
            }

            if (soldier.currentAmmoCapacity >= soldier.totalAmmoCapacity) return true;

            return false;
        }

        private IEnumerator FindClosestAmmobox(Player player)
        {
            lookingForAmmoboxes = true;

            if (Gamesystem.Instance.GameobjectSelector.structures.TryGetValue(typeof(AmmoBox), out var ammoboxes))
            {
                var position = player.GetPosition();

                var potentialTargets = ammoboxes.Select(ab => new { s = ab, pos = ab.GetAccessPointWorldPos()}).Where(ab => ab.pos.HasValue).ToList();

                var mp = MultiTargetPath.Construct(position, potentialTargets.Select(pt => pt.pos.Value).ToArray(), null, null);

                mp.pathsForAll = true;
                AstarPath.StartPath(mp);
                yield return player.StartCoroutine(mp.WaitForPath());

                var closestPathIndex = mp.chosenTarget;

                if (closestPathIndex > -1)
                {
                    this.targetAmmobox = (AmmoBox) potentialTargets[closestPathIndex].s;
                }
            }

            if(targetAmmobox == null || !targetAmmobox.isAlive)
            {
                Terminate();
            }

            lookingForAmmoboxes = false;
        }

        private IEnumerator Reload(Player player)
        {
            isFetchingAmmo = true;
            Gamesystem.Instance.GamespaceCanvas.AddMessage(player.GetPosition(), "fetching ammo", 1f);

            yield return new WaitForSeconds(player.fetchAmmoSpeed);

            if (CanUpdate(player) && !CanTerminate(player))
            {
                if (Utils.DistSqr(player.GetPosition(), targetAmmobox.GetBoundsPosition(player.GetPosition())) < player.interractionDistance)
                {
                    player.Resupply();
                }
            }

            isFetchingAmmo = false;
            Terminate();
        }

        public override ActivityUpdateResult Update(Character character)
        {
            if (!lookingForAmmoboxes && targetAmmobox == null)
            {
                character.StartCoroutine(FindClosestAmmobox((Player) character));
            }
            else if (targetAmmobox != null && !isFetchingAmmo)
            {
                var player = (Player) character;
                if (Utils.DistSqr(player.GetPosition(), targetAmmobox.GetBoundsPosition(player.GetPosition())) < player.interractionDistance)
                {
                    Debug.DrawLine(player.GetPosition(), targetAmmobox.GetBoundsPosition(player.GetPosition()));
                    player.StartCoroutine(Reload(player));
                }
                else // go closer
                {
                    if (!character.HasMoveTarget())
                    {
                        var pos = targetAmmobox.GetAccessPointWorldPos();

                        if (pos.HasValue)
                        {
                            if (Utils.DistSqr(player.GetPosition(), pos.Value) < player.interractionDistance)
                            {
                                // move a bit closer towards the object
                                player.SetMoveTarget(() => targetAmmobox.GetBoundsPosition(player.GetPosition()), false, null, () => PathNotAccessibleAction(character), true);
                            }
                            else
                            {
                                if (Utils.PathExists(player.GetPosition(), pos.Value))
                                {
                                    player.SetMoveTarget(() => pos.Value, false, null, () => PathNotAccessibleAction(character), true);
                                }
                            }
                        }
                        else
                        {
                            return ActivityUpdateResult.TerminateActivity;
                        }
                    }
                }
            }

            return ActivityUpdateResult.Ok;
        }

        private void PathNotAccessibleAction(Character character)
        {
            this.Terminate();
        }

        public override void SaveReferences(Character owner)
        {
            if (targetAmmobox != null)
            {
                targetAmmoboxId = targetAmmobox.GetSavedEntityId();
            }
        }

        public override void RestoreReferences(Character owner)
        {
            if (targetAmmoboxId > 0)
            {
                targetAmmobox = (AmmoBox) Gamesystem.Instance.GetEntityById(targetAmmoboxId);
            }
        }

        public override ActivityType GetActivityType()
        {
            return ActivityType.Combat;
        }
    }
}
