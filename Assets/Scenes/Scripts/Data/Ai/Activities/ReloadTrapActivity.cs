using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Data.Ai.Work;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Data.Ai.Activities
{
    [JsonObject(MemberSerialization.OptIn)]
    public class ReloadTrapActivity : Activity
    {
        [JsonProperty] public List<long> assignedTrapIds;
        public List<Trap> assignedTraps;

        private bool isReloading = false;

        public ReloadTrapActivity(Trap t)
        {
            this.assignedTraps = new List<Trap>();
            this.assignedTraps.Add(t);
        }

        public bool AddTrap(Trap t, Character character)
        {
            var worker = (Worker) character;

            if (t != null && t.isAlive)
            {
                if (!assignedTraps.Contains(t))
                {
                    assignedTraps.Add(t);
                }

                return true;
            }

            return false;
        }

        public override bool OnStart(Character character)
        {
            if (assignedTraps != null)
            {
                foreach (Trap trap in assignedTraps)
                {
                    trap.assignedWorkers.Add(character);
                }
            }

            return true;
        }

        public override void OnRelease(Character character)
        {
            if (assignedTraps != null)
            {
                foreach (Trap trap in assignedTraps)
                {
                    trap.assignedWorkers.Remove(character);
                }

                assignedTraps = null;
            }
        }

        public override bool CanTerminate(Character player)
        {
            return assignedTraps == null || !assignedTraps.Any() || assignedTraps.All(t => !t.isAlive);
        }

        public override bool CanUpdate(Character character)
        {
            return character.attackTarget == null;
        }

        private Trap currentLoadingTrap;
        private List<Trap> roundLoadedTraps = new List<Trap>();

        public override int Update(Character character)
        {
            if (isReloading)
            {
                return SUCCESS;
            }

            var worker = (Worker) character;

            //TODO musi projit alespon k jedny pasti

            if (currentLoadingTrap != null && !currentLoadingTrap.isAlive)
            {
                currentLoadingTrap.assignedWorkers.Remove(character);
                currentLoadingTrap = null;
            }

            // remove dead traps
            foreach (Trap trap in this.assignedTraps.Where(t => !t.isAlive).ToArray())
            {
                trap.assignedWorkers.Remove(character);
                this.assignedTraps.Remove(trap);
            }

            // check if no trap needs loading - wait for next update
            if (this.assignedTraps.Where(t => t.isAlive).All(t => !t.CanReload()))
            {
                var closest = this.assignedTraps.Where(t => t.isAlive)
                    .Select(t => t.GetWorkerAccessPointWorldPos())
                    .Where(t => t.HasValue).Select(t => t.Value)
                    .Where(t => Utils.PathExists(worker.GetPosition(), t))
                    .OrderBy(t => Utils.Dist(worker.GetPosition(), t))
                    .ToArray();

                if (closest.Any())
                {
                    worker.SetMoveTarget(() => closest.First(), false, null, () => PathNotAccessibleAction(character), true);
                }

                currentLoadingTrap = null;
                return SUCCESS;
            }

            if (currentLoadingTrap == null)
            {
                currentLoadingTrap = this.assignedTraps.Where(t => t.isAlive && t.CanReload()).Where(t => !roundLoadedTraps.Contains(t)).OrderBy(t => Utils.Dist(t.GetPosition(), worker.GetPosition()))
                    .FirstOrDefault();

                if (currentLoadingTrap == null)
                {
                    if (!roundLoadedTraps.Any()) // zadny pasti k nabiti - prerusit aktivitu
                    {
                        return TERMINATE;
                    }
                    else
                    {
                        roundLoadedTraps.Clear();
                        return 0; // restart immediatelly
                    }
                }
                else
                {
                    roundLoadedTraps.Add(currentLoadingTrap);   
                }
            }

            if (Utils.DistSqr(worker.GetPosition(), currentLoadingTrap.GetBoundsPosition(worker.GetPosition())) < worker.workDistance)
            {
                if (currentLoadingTrap.CanReload())
                {
                    worker.StartCoroutine(Reload(worker, currentLoadingTrap));
                }
            }
            else // go closer
            {
                if (!character.HasMoveTarget())
                {
                    var pos = currentLoadingTrap.GetWorkerAccessPointWorldPos();

                    if (pos.HasValue && Utils.PathExists(worker.GetPosition(), pos.Value))
                    {
                        worker.SetMoveTarget(() => pos.Value, false, null, () => PathNotAccessibleAction(character), true);

                        return 1000; // next update in 1 sec
                    }
                    else
                    {
                        Debug.LogWarning("no access point to assigned trap. Refresh");
                        
                        return TERMINATE;
                    }
                }
            }

            return SUCCESS;
        }

        private void PathNotAccessibleAction(Character character)
        {
            this.Terminate();
        }

        public override void SaveReferences(Character owner)
        {
            if (assignedTraps != null)
            {
                assignedTrapIds = assignedTraps.Select(t => t.GetSavedEntityId()).ToList();
            }
        }

        public override void RestoreReferences(Character owner)
        {
            if (assignedTrapIds != null)
            {
                assignedTraps = assignedTrapIds.Select(id => (Trap) Gamesystem.Instance.GetEntityById(id)).ToList();
            }
        }

        public override ActivityType GetActivityType()
        {
            return ActivityType.Work;
        }

        private IEnumerator Reload(Worker worker, Trap trap)
        {
            isReloading = true;

            Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "reloading", 1f);

            yield return new WaitForSeconds(worker.reloadTrapSpeed);

            if (CanUpdate(worker) && !CanTerminate(worker))
            {
                if (Utils.DistSqr(worker.GetPosition(), trap.GetBoundsPosition(worker.GetPosition())) < worker.workDistance)
                {
                    trap.Reload(true);
                }
            }

            this.currentLoadingTrap = null;

            isReloading = false;
        }
    }
}
