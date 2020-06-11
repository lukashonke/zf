using System;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Rooms;
using Assets.Scenes.Scripts.Util;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Soldiers
{
    public class BarracksModule : AiModule
    {
        public float maxDistToReturn = 1f;

        public BarracksModule(ref float updateInterval) : base(ref updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            var soldier = (Mono.Entities.Characters.Soldier) character;

            if (soldier.focus == SoldierFocus.None && soldier.attackTarget == null && !soldier.isCurrentlyAttacking && !soldier.HasMoveTarget())
            {
                var room = RoomUtils.GetNearestRoom(RoomType.Barracks);
                if (room != null)
                {
                    Func<Vector3> posFunc = () => RoomUtils.GetRandomRoomPosition(room);

                    character.SetMoveTarget(posFunc, false, Random.Range(0, 1f));
                }
            }
        }
    }
}
