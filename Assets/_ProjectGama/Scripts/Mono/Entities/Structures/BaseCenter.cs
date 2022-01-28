using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Scenarios;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.TestTools;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class BaseCenter : Structure
    {
        public int baseCenterPathfindingTag;
        
        public BaseCenter()
        {
        }

        public override int GetStructurePathfindingTag()
        {
            return baseCenterPathfindingTag;
        }

        public override bool HasSpawnWaypoint()
        {
            return true;
        }

        public IEnumerator ReviveHero(PrefabIds prefabId, int level, float duration = 60f)
        {
            while (duration > 0)
            {
                Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info, Guid.NewGuid().GetHashCode(), $"Hero revive!", $"Your hero will be revived in {duration} seconds.", 1f, Gamesystem.Instance.visualSettings.GetPrefabIcon(prefabId));
                yield return new WaitForSeconds(1);
                duration--;
            }

            var heroPrefab = Gamesystem.Instance.GetPrefabById((int)prefabId);
            var spawned = Gamesystem.CreateObject(heroPrefab, spawnUnitPosition.transform.position, spawnUnitPosition.transform.rotation, true);
            Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info, Guid.NewGuid().GetHashCode(), $"Hero revive!", $"Your hero was revived.", 10f, Gamesystem.Instance.visualSettings.GetPrefabIcon(prefabId));

            if (level > 1)
            {
                var soldier = spawned.GetEntity() as Soldier;
                
                if (soldier.level < level)
                {
                    for (int i = soldier.level; i < level; i++)
                    {
                        soldier.LevelUp(silent: true);
                    }
                }
            }
        }

        public override void OnDie(Entity killer)
        {
            base.OnDie(killer);

            var loseCondition = Gamesystem.Instance.scenarioSettings.loseConditions.FirstOrDefault(c => c.conditionType == LoseConditionType.LostBaseCenter);
            if (loseCondition != null)
            {
                if (loseCondition.CanTrigger())
                {
                    loseCondition.Trigger();
                }
            }
        }
    }
}
