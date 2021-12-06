using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using QFSW.QC;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Util
{
    public static class CheatUtils
    {
        [Command("setlevel")]
        public static void SetLevel(int level)
        {
            var selected = Gamesystem.Instance.GameobjectSelector.GetSelectedCharacters();

            if (selected.Any())
            {
                foreach (Character character in selected)
                {
                    if (character.level < level)
                    {
                        for (int i = character.level; i < level; i++)
                        {
                            character.LevelUp();
                        }
                    }
                }
            }
        }
        
        [Command("stats")]
        public static void Stats()
        {
            Debug.Log("=====");
            Debug.Log("AI | Top priority: " + GameobjectHolder.Instance.zombies.Count(p => p.currentAiOptimizationStatus == AiOptimizationStatus.TopPriority));
            Debug.Log("AI | Medium priority: " + GameobjectHolder.Instance.zombies.Count(p => p.currentAiOptimizationStatus == AiOptimizationStatus.MediumPriority));
            Debug.Log("AI | Low priority: " + GameobjectHolder.Instance.zombies.Count(p => p.currentAiOptimizationStatus == AiOptimizationStatus.LowPriority));
            
            Debug.Log("Physics | Default: " + GameobjectHolder.Instance.zombies.Count(p => p.currentPhysicsOptimizationStatus == PhysicsOptimizationStatus.Default));
            Debug.Log("Physics | AwayAndMoving: " + GameobjectHolder.Instance.zombies.Count(p => p.currentPhysicsOptimizationStatus == PhysicsOptimizationStatus.AwayAndMoving));
            Debug.Log("Physics | AwayAndNotMoving: " + GameobjectHolder.Instance.zombies.Count(p => p.currentPhysicsOptimizationStatus == PhysicsOptimizationStatus.AwayAndNotMoving));

            var objs = GameobjectHolder.Instance;

            /*int awake = 0;
            int sleeping = 0;
            List<string> awakes = new List<string>();
            foreach (var entity in objs.references.Values)
            {
                if (entity.rb != null)
                {
                    if (entity.rb.IsSleeping())
                    {
                        sleeping++;
                    }
                    else
                    {
                        awake++;
                        awakes.Add(entity.gameObject.name);
                    }
                }
            }
            
            Debug.Log("RBs Awake: " + string.Join(", ", awakes));
            Debug.Log("RBs Awake / Sleeping: " + awake + " / " + sleeping);*/
        }
    }
}