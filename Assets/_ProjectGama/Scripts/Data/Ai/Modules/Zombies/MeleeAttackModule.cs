using System.Linq;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Zombies
{
    /// <summary>
    /// if attack target is nearby, melee attack him
    /// </summary>
    public class MeleeAttackModule : AiModule
    {
        public MeleeAttackModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }
        
        public override bool CanUpdate(Character character)
        {
            return base.CanUpdate(character) && character.IsDefaultAiState() && character.IsAiFullyEnabled();
        }

        public override void OnUpdate(Character character)
        {
            if (character.attackingDisabled) return;

            if (character.attackTarget != null && character.attackTarget.isAlive)
            {
                if (character.CanBeginMeleeAttack(character.attackTarget.gameObject))
                {
                    var dist = Utils.Dist2(character.attackTarget.GetBoundsPosition(character.GetPosition()), character.GetPosition());

                    if (character.combat.IsWithinAttackRange(dist, true))
                    {
                        if (character.nextMeleeAttackTime < Time.time)
                        {
                            //character.SetMovementAutorotation(false);
                            //character.SetRotationTarget(characterAi.AttackTarget.GetPosition());

                            character.BeginMeleeAttack(character.attackTarget.gameObject);
                        }
                    }
                }
            }
            else if (character is Zombie z && character.isBlockedInCrowd && (Time.time - character.blockedTime > Gamesystem.Instance.pathfindingSettings.minStuckedInGroupDurationToAttackNearbyStructure))
            {
                if (z.nearbyStructures.Any() && character.nextMeleeAttackTime < Time.time)
                {
                    for (var index = 0; index < z.nearbyStructures.Count; index++)
                    {
                        Structure structure = z.nearbyStructures[index];
                        var dist = Utils.Dist2(structure.GetBoundsPosition(character.GetPosition()), character.GetPosition());

                        if (character.combat.IsWithinAttackRange(dist, true))
                        {
                            character.BeginMeleeAttack(structure.gameObject);
                        }
                    }
                }
            }
        }
    }
}
