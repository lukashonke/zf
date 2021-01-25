using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEditor;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Zombies
{
    /// <summary>
    /// if touching some enemy Structure constantly (eg. leaning on walls), after some time, start destroying it
    /// </summary>
    public class NotifyTileModule : AiModule
    {
        private Vector3Int previousTile;

        public NotifyTileModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character)
        {
        }


        private void NotifyTile(Vector3Int tile, Zombie zombie)
        {
            zombie.positionInt = tile;

            Gamesystem.Instance.TileNotifier.NotifyZombieOnTile(tile, zombie);
        }

        public override void OnUpdate(Character character)
        {
            var zombie = (Zombie) character;

            var pos = zombie.GetPosition();

            var posInt = Gamesystem.Instance.StructuresTilemap.WorldToCell(pos);

            if (posInt != previousTile)
            {
                NotifyTile(posInt, zombie);
                previousTile = posInt;
            }
        }
    }
}
