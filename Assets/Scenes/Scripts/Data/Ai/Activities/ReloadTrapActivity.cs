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
        [JsonProperty] public long assignedTrapId;
        public Trap assignedTrap { get; private set; }

        private bool isReloading = false;

        public ReloadTrapActivity(Trap t)
        {
            this.assignedTrap = t;
        }

        public override bool OnStart(Character character)
        {
            if (assignedTrap != null)
            {
                assignedTrap.assignedWorkers.Add(character);
            }

            return true;
        }

        public override void OnRelease(Character character)
        {
            if (assignedTrap != null)
            {
                assignedTrap.assignedWorkers.Remove(character);
                assignedTrap = null;
            }
        }

        public override bool CanTerminate(Character player)
        {
            return assignedTrap == null || !assignedTrap.isAlive;
        }

        public override bool CanUpdate(Character character)
        {
            return character.attackTarget == null;
        }

        public override ActivityUpdateResult Update(Character character)
        {
            if (isReloading)
            {
                return ActivityUpdateResult.Ok;
            }

            var worker = (Worker) character;

            if (Utils.DistSqr(worker.GetPosition(), assignedTrap.GetBoundsPosition(worker.GetPosition())) < worker.workDistance)
            {
                if (assignedTrap.CanReload())
                {
                    worker.StartCoroutine(Reload(worker, assignedTrap));
                }
            }
            else // go closer
            {
                if (!character.HasMoveTarget())
                {
                    var pos = assignedTrap.GetWorkerAccessPointWorldPos();

                    if (pos.HasValue && Utils.PathExists(worker.GetPosition(), pos.Value))
                    {
                        worker.SetMoveTarget(() => pos.Value, false, null, () => PathNotAccessibleAction(character), true);
                    }
                    else
                    {
                        Debug.LogWarning("no access point to assigned trap. Refresh");
                        
                        return ActivityUpdateResult.TerminateActivity;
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
            if (assignedTrap != null)
            {
                assignedTrapId = assignedTrap.GetSavedEntityId();
            }
        }

        public override void RestoreReferences(Character owner)
        {
            if (assignedTrapId > 0)
            {
                assignedTrap = (Trap) Gamesystem.Instance.GetEntityById(assignedTrapId);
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
                    assignedTrap.Reload(true);
                }
            }

            isReloading = false;
        }
    }
}
