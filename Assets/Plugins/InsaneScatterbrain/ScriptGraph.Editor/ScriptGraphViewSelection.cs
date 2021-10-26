using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine.UIElements;
using UnityNode = UnityEditor.Experimental.GraphView.Node;

namespace InsaneScatterbrain.ScriptGraph.Editor
{
    public class ScriptGraphViewSelection
    {
        private readonly ScriptGraphView graphView;
        
        private List<ScriptNodeView> scriptNodeViews;
        private List<GroupNodeView> groupNodeViews;
        private List<Edge> edges;

        public IReadOnlyCollection<ScriptNodeView> ScriptNodeViews => scriptNodeViews.AsReadOnly();
        public IReadOnlyCollection<GroupNodeView> GroupNodeViews => groupNodeViews.AsReadOnly();
        public IReadOnlyCollection<Edge> Edges => edges.AsReadOnly();
        
        public bool SelectedItemInGroup { get; private set; }
        
        public bool IsNodeSelected => ScriptNodeViews.Count > 0 || GroupNodeViews.Count > 0;
        public int CountSelected
        {
            get
            {
                var count = 0;
                if (scriptNodeViews != null) count += scriptNodeViews.Count;
                if (groupNodeViews != null) count += groupNodeViews.Count;
                return count;
            }
        }

        public ScriptGraphViewSelection(ScriptGraphView graphView)
        {
            this.graphView = graphView;
        }
        
        public void Update()
        {
            scriptNodeViews = new List<ScriptNodeView>();
            groupNodeViews = new List<GroupNodeView>();
            edges = new List<Edge>();
            SelectedItemInGroup = false;
            
            foreach (var selectable in graphView.selection)
            {
                if (selectable is Edge edge)
                {
                    edges.Add(edge);
                    continue;
                }

                if (selectable is GroupNodeView selectedGroupNode)
                {
                    groupNodeViews.Add(selectedGroupNode);
                    continue;
                }
                
                if (!(selectable is ScriptNodeView selectedNodeView)) continue;

                scriptNodeViews.Add(selectedNodeView);

                var referenceNode = selectedNodeView.userData as ReferenceNode;
                
                if (!graphView.Graph.GroupNodes.Any(groupNode => groupNode.Contains(selectedNodeView.Node) || referenceNode != null && groupNode.Contains(referenceNode))) continue;
                
                if (!SelectedItemInGroup)
                {
                    SelectedItemInGroup = true;
                }
            }
        }

        public void SelectGroup(GroupNodeView selectedGroupNodeView)
        {
            graphView.ClearSelection();
            graphView.AddToSelection(selectedGroupNodeView);

            foreach (var element in selectedGroupNodeView.containedElements)
            {
                if (!(element is UnityNode selectedNodeView)) continue;

                var ports = selectedNodeView.Query<Port>().ToList();

                foreach (var port in ports)
                {
                    foreach (var connection in port.connections)
                    {
                        graphView.AddToSelection(connection);
                    }
                }
                            
                graphView.AddToSelection(element);
            }

            Update();
        }
    }
}