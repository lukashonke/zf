using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Pathfinding;
using UnityEngine;
using GraphNode = Pathfinding.GraphNode;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Other
{
    /// <summary>
    /// //TODO remove?
    /// </summary>
    public class ModifyGraphNodesModule : AiModule
    {
        public ModifyGraphNodesModule(float updateInterval) : base(updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
            
        }

        private List<GraphNode> previousUpdate = new List<GraphNode>();

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
            foreach (GraphNode graphNode in previousUpdate)
            {
                ((GridNode) graphNode).SetHasZombie(false);
            }

            var graph = AstarPath.active;
            var pos = character.GetPosition();
            var node = graph.GetNearest(pos).node;

            previousUpdate.Clear();

            node.GetConnections(previousUpdate.Add);

            foreach (var toUpdateNode in previousUpdate)
            {
                ((GridNode) toUpdateNode).SetHasZombie(true);
            }

            //var points = PathUtilities.GetPointsOnNodes(new List<GraphNode> {graph.GetNearest(pos).node}, 10, 0.1f);
            /*foreach (var point in points)
            {
                Debug.DrawLine(character.GetPosition(), point, Color.red, 1f);
            }*/
        }
    }
}
