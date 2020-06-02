using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using Pathfinding;
using UnityEngine;
using Trap = Assets.Scenes.Scripts.Mono.Entities.Traps.Trap;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Worker
{
    public class FindWorkModule : AiModule
    {
        private bool workFound = false;

        public FindWorkModule(ref float updateInterval) : base(ref updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {

        }

        public override void Activate(Character character, BaseAi characterAi, bool activated)
        {
            base.Activate(character, characterAi, activated);

            if (activated)
            {
                workFound = false;
            }
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            if (!workFound && character.AttackTarget == null)
            {
                workFound = true;

                Gamesystem.Instance.Queue.Enqueue(new QueueJob
                {
                    Owner = character,
                    Coroutine = FindWork(character, characterAi)
                });

                //character.StartCoroutine();
            }
        }

        public IEnumerator FindWork(Character character, BaseAi characterAi)
        {
            if (character is Mono.Entities.Characters.Worker worker)
            {
                var availableTraps = Gamesystem.Instance.Traps;

                Mono.Entities.Traps.Trap foundTrap = null;

                var traps = availableTraps.Where(t => t.assignedWorkers.Count == 0).GroupBy(t => t.assignedWorkers.Count).ToList();

                foreach (var groupedTraps in traps.OrderBy(t => t.Key))
                {
                    var possibleTraps = groupedTraps.Select(t => new
                    {
                        Trap = t,
                        Path = t.GetWorkerAccessPointWorldPos()
                    }).Where(t => t.Path.HasValue).ToArray();

                    if (possibleTraps.Length == 0)
                    {
                        continue;
                    }

                    Vector3[] possibleTrapPositions = possibleTraps.Select(pt => pt.Path.Value).ToArray();

                    // create path
                    var mp = MultiTargetPath.Construct(worker.GetPosition(), possibleTrapPositions, null, null);
                    mp.pathsForAll = true;
                    AstarPath.StartPath(mp);
                    yield return character.StartCoroutine(mp.WaitForPath());

                    var closestPathIndex = mp.chosenTarget;

                    if (closestPathIndex > -1)
                    {
                        var selectedTrap = possibleTraps[closestPathIndex].Trap;
                        foundTrap = selectedTrap;
                        break;
                    }
                }

                if (foundTrap != null)
                {
                    worker.AssignTrap(foundTrap);
                    characterAi.SetModuleActivated(character, typeof(ReloadTrapModule), true);
                    Gamesystem.Instance.FreeWorkers.Remove(worker);
                }
                else
                {
                    // no trap to work on found
                    characterAi.SetModuleActivated(character, typeof(ReloadTrapModule), false);
                    workFound = false;
                    Gamesystem.Instance.FreeWorkers.Add(worker);
                }
            }
            else
            {
                throw new Exception("null worker");
            }
        }
    }
}
