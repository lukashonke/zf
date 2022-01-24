using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Pathfinding;
using GraphNode = Pathfinding.GraphNode;

namespace Assets._ProjectGama.Scripts.Data.Ai.Modules.Other
{
//    /// <summary>
//    /// //TODO remove?
//    /// this module is supposed to update Pathfinding nodes in entity's current position
//    /// </summary>
//    public class ModifyGraphNodesModule : AiModule
//    {
//        public ModifyGraphNodesModule(float updateInterval) : base(updateInterval)
//        {
//        }
//
//        public override void OnStart(Character character)
//        {
//            
//        }
//
//        private List<GraphNode> previousUpdate = new List<GraphNode>();
//
//        public override void OnUpdate(Character character)
//        {
//            foreach (GraphNode graphNode in previousUpdate)
//            {
//                ((GridNode) graphNode).SetIsDangerous(false);
//            }
//
//            var graph = AstarPath.active;
//            var pos = character.GetPosition();
//            var node = graph.GetNearest(pos).node;
//
//            previousUpdate.Clear();
//
//            node.GetConnections(previousUpdate.Add);
//
//            foreach (var toUpdateNode in previousUpdate)
//            {
//                ((GridNode) toUpdateNode).SetIsDangerous(true);
//            }
//
//            //var points = PathUtilities.GetPointsOnNodes(new List<GraphNode> {graph.GetNearest(pos).node}, 10, 0.1f);
//            /*foreach (var point in points)
//            {
//                Debug.DrawLine(character.GetPosition(), point, Color.red, 1f);
//            }*/
//        }
//    }
}
