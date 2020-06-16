using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Data.Ai.Work;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using Trap = Assets.Scenes.Scripts.Mono.Entities.Traps.Trap;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Worker
{
    /*public class ReloadTrapModule : AiModule
    {
        private bool isReloading = false;

        public ReloadTrapModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {

        }

        public override void Activate(Character character, BaseAi characterAi, bool activate)
        {
            base.Activate(character, characterAi, activate);
        }

        public override bool CanUpdate(Character character, BaseAi characterAi)
        {
            if (!base.CanUpdate(character, characterAi)) return false;

            var worker = (Mono.Entities.Characters.Worker) character;

            ReloadTrapWork reloadTrapWork = worker.GetWork<ReloadTrapWork>();
            if (reloadTrapWork != null && character.attackTarget == null && !isReloading)
            {
                return true;
            }

            return false;
        }

        private IEnumerator Reload(Mono.Entities.Characters.Worker worker, BaseAi characterAi, Mono.Entities.Traps.Trap trap)
        {
            if (!CanUpdate(worker, characterAi))
            {
                yield break;
            }

            isReloading = true;

            Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "reloading", 1f);

            yield return new WaitForSeconds(worker.reloadTrapSpeed);

            if (CanUpdate(worker, characterAi))
            {
                var reloadTrapWork = worker.GetWork<ReloadTrapWork>();

                if (Utils.DistSqr(worker.GetPosition(), trap.GetBoundsPosition(worker.GetPosition())) < worker.workDistance)
                {
                    reloadTrapWork.assignedTrap.Reload(true);
                }

                isReloading = false;
            }
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var worker = (Mono.Entities.Characters.Worker) character;

            ReloadTrapWork reloadTrapWork = worker.GetWork<ReloadTrapWork>();

            if (reloadTrapWork.assignedTrap == null || !reloadTrapWork.assignedTrap.isAlive)
            {
                worker.ResetWork();
                return;
            }

            if (Utils.DistSqr(worker.GetPosition(), reloadTrapWork.assignedTrap.GetBoundsPosition(worker.GetPosition())) < worker.workDistance)
            {
                if (reloadTrapWork.assignedTrap.CanReload())
                {
                    worker.StartCoroutine(Reload(worker, characterAi, reloadTrapWork.assignedTrap));
                }
            }
            else // go closer
            {
                if (!character.HasMoveTarget())
                {
                    var pos = reloadTrapWork.assignedTrap.GetWorkerAccessPointWorldPos();

                    if (pos.HasValue && Utils.PathExists(worker.GetPosition(), pos.Value))
                    {
                        //Debug.DrawLine(character.GetPosition(), pos.Value, Color.cyan, 1f);
                        worker.SetMoveTarget(() => pos.Value, false, null, () => PathNotAccessibleAction(character, characterAi), true);
                    }
                    else
                    {
                        Debug.LogWarning("no access point to assigned trap. Refresh");
                        worker.ResetWork();
                    }
                }
            }
        }

        private void PathNotAccessibleAction(Character character, BaseAi characterAi)
        {
            character.ResetWork();
        }
    }*/
}
