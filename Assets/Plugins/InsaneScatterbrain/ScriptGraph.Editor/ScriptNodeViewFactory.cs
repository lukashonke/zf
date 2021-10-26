using System;

namespace InsaneScatterbrain.ScriptGraph.Editor
{
    /// <summary>
    /// Factory for script node views.
    /// </summary>
    public class ScriptNodeViewFactory
    {
        private readonly ScriptNodeViewTypesRegistry nodeViewTypesRegistry;
        
        /// <summary>
        /// Create the factory.
        /// </summary>
        /// <param name="nodeViewTypesRegistry">The node types registry.</param>
        public ScriptNodeViewFactory(ScriptNodeViewTypesRegistry nodeViewTypesRegistry)
        {
            this.nodeViewTypesRegistry = nodeViewTypesRegistry;
        }
        
        /// <summary>
        /// Creates a new node view for the given node.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <param name="graphView">The graph view.</param>
        /// <returns>The new node view.</returns>
        public ScriptNodeView CreateNodeViewForNode(IScriptNode node, ScriptGraphView graphView)
        {
            var nodeViewType = typeof(ScriptNodeView);
            if (node is ConstantNode constantNode)
            {
                nodeViewType = nodeViewTypesRegistry.NodeViewTypeByConstantType[constantNode.ConstType];
            }
            else if (nodeViewTypesRegistry.NodeViewTypeByNodeType.ContainsKey(node.GetType())) 
            {
                nodeViewType = nodeViewTypesRegistry.NodeViewTypeByNodeType[node.GetType()];
            }
            
            var nodeView = (ScriptNodeView) Activator.CreateInstance(nodeViewType, node, graphView);
            
            nodeView.Initialize();
            nodeView.SetPosition(node.Position);

            return nodeView;
        }
    }
}