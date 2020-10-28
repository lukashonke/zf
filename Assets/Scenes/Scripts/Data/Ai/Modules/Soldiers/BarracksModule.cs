using System;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Rooms;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers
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
            var soldier = (Mono.Entities.Characters.Soldier) character;

            if (soldier.focus == SoldierFocus.None && soldier.attackTarget == null && !soldier.isCurrentlyMeleeAttacking && !soldier.HasMoveTarget())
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
