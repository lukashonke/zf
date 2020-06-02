using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using Trap = Assets.Scenes.Scripts.Mono.Entities.Traps.Trap;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Worker
{
    public class ReloadTrapModule : AiModule
    {
        private bool activated = false;

        private bool isReloading = false;

        public ReloadTrapModule(ref float updateInterval) : base(ref updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {

        }

        public override void Activate(Character character, BaseAi characterAi, bool activate)
        {
            base.Activate(character, characterAi, activated);

            if (activate)
            {

            }

            activated = activate;
        }

        private IEnumerator Reload(Mono.Entities.Characters.Worker worker, Mono.Entities.Traps.Trap trap)
        {
            isReloading = true;

            Gamesystem.Instance.GamespaceCanvas.AddMessage(worker.GetPosition(), "reloading", 1f);

            yield return new WaitForSeconds(worker.reloadSpeed);

            if (Utils.DistSqr(worker.GetPosition(), trap.GetBoundsPosition(worker.GetPosition())) < worker.workDistance)
            {
                worker.assignedTrap.Reload(true);
            }

            isReloading = false;
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            //TODO when cant find move target, reset it

            if (activated && character.AttackTarget == null && !isReloading)
            {
                var worker = character as Mono.Entities.Characters.Worker;
                if (worker == null)
                {
                    throw new Exception("null worker");
                }

                if (worker.assignedTrap == null || !worker.assignedTrap.isAlive)
                {
                    activated = false;
                    characterAi.SetModuleActivated(character, typeof(FindWorkModule), true);
                    return;
                }

                if (Utils.DistSqr(worker.GetPosition(), worker.assignedTrap.GetBoundsPosition(worker.GetPosition())) < worker.workDistance)
                {
                    if (worker.assignedTrap.CanReload())
                    {
                        worker.StartCoroutine(Reload(worker, worker.assignedTrap));
                    }
                }
                else // go closer
                {
                    if (!character.HasMoveTarget())
                    {
                        var pos = worker.assignedTrap.GetWorkerAccessPointWorldPos();

                        if (pos.HasValue)
                        {
                            Debug.DrawLine(character.GetPosition(), pos.Value, Color.cyan, 1f);
                            worker.SetMoveTarget(pos);
                        }
                        else
                        {
                            Debug.LogWarning("no access point to assigned trap. Refresh");
                            characterAi.SetModuleActivated(character, typeof(FindWorkModule), true);
                            activated = false;
                        }
                    }
                }
            }
        }
    }
}
