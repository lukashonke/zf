using System;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Soldiers
{
    /// <summary>
    /// if barracks exists and nothing better to do, go there
    /// TODO remove from game, this is a test functionality
    /// </summary>
    public class BarracksModule : AiModule
    {
        public float maxDistToReturn = 1f;

        public BarracksModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var soldier = (Soldier) character;

            if (soldier.soldierGuardingFocus == SoldierFocus.None && soldier.attackTarget == null && !soldier.isCurrentlyMeleeAttacking && !soldier.HasMoveTarget())
            {
                var room = RoomUtils.GetNearestRoom(RoomType.Barracks, soldier.GetPosition());
                if (room != null)
                {
                    Func<Vector3> posFunc = () => RoomUtils.GetRandomRoomPosition(room);

                    character.SetMoveTarget(posFunc, false, Random.Range(0, 1f));
                }
            }
        }
    }
}
