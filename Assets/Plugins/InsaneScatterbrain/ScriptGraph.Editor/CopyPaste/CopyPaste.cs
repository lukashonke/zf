using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InsaneScatterbrain.ScriptGraph.Editor;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using UnityNode = UnityEditor.Experimental.GraphView.Node;

namespace InsaneScatterbrain.ScriptGraph
{
    public class CopyPaste
    {
        private static readonly Vector2 DuplicationOffset = new Vector2(20, 20);
        
        private readonly ScriptGraphView graphView;
        private readonly ScriptGraphViewSelection selection;
        
        private readonly List<ISelectable> newSelectionQueue = new List<ISelectable>();
        
        private CopyData copyCutData;

        public bool HasCopyData => copyCutData != null && !copyCutData.IsEmpty;

        public CopyPaste(ScriptGraphView graphView, ScriptGraphViewSelection selection)
        {
            this.graphView = graphView;
            this.selection = selection;
        }

        public void CopySelection()
        {
            copyCutData = CopySelectionData();
        }

        public void CutSelection()
        {
            Undo.RegisterCompleteObjectUndo(graphView.Graph, "Cut");
            
            copyCutData = CopySelectionData();
            graphView.DeleteSelection();
            
            EditorUtility.SetDirty(graphView.Graph);
        }
        
        public void PasteSelection(Vector2? position = null)
        {
            Undo.RegisterCompleteObjectUndo(graphView.Graph, "Paste");

            if (position != null)
            {
                PasteSelection(-copyCutData.SelectionCenter + position.Value, copyCutData);
            }
            else
            {
                var viewPortCenter = graphView.ChangeCoordinatesTo(graphView.contentViewContainer, graphView.localBound.center);
                PasteSelection(-copyCutData.SelectionCenter + viewPortCenter, copyCutData);
            }
        }
        
        public void DuplicateSelection()
        {
            Undo.RegisterCompleteObjectUndo(graphView.Graph, "Duplicate");
            
            var duplicateData = CopySelectionData();
            PasteSelection(DuplicationOffset, duplicateData);
        }

        private CopyData CopySelectionData()
        {
            if (selection.CountSelected == 1 && selection.GroupNodeViews.Count == 1)
            {
                // If a single group has been selected, duplicate the entire group.
                selection.SelectGroup(selection.GroupNodeViews.First());
            }
            
            var factory = new NodeFactory(graphView);
            var duplicator = new NodeDuplicator(factory);

            var data = new CopyData();

            var copyViews = new HashSet<ScriptNodeView>();
            
            var copyNodesByOriginalView = new Dictionary<UnityNode, IScriptNode>();
            var referenceNodesByOriginalView = new Dictionary<UnityNode, ReferenceNode>();
            var copyNodesByOriginalNode = new Dictionary<IScriptNode, IScriptNode>();
            var referenceNodesByOriginalNode = new Dictionary<ReferenceNode, ReferenceNode>();
            
            data.SelectionCenter = Vector2.zero;
            var numSelectedNodes = 0;

            foreach (var selectedNodeView in selection.ScriptNodeViews)
            {
                if (selectedNodeView.userData != null)
                {
                    // Is reference node.
                    var referenceNode = (ReferenceNode) selectedNodeView.userData;
                    var providerNode = (IProviderNode) selectedNodeView.Node;
                    
                    var newReferenceNode = new ReferenceNode(providerNode);
                    newReferenceNode.Position = referenceNode.Position;

                    data.ReferenceNodes.Add(newReferenceNode);
                    
                    referenceNodesByOriginalView.Add(selectedNodeView, newReferenceNode);
                    referenceNodesByOriginalNode.Add(referenceNode, newReferenceNode);

                    data.SelectionCenter += referenceNode.Position.position;
                    numSelectedNodes++;
                }
                else
                {
                    var newNode = duplicator.CreateCopy(selectedNodeView.Node);
                    newNode.Position = selectedNodeView.Node.Position;
                    data.ScriptNodes.Add(newNode);
                    copyViews.Add(selectedNodeView);
                    
                    copyNodesByOriginalView.Add(selectedNodeView, newNode);
                    copyNodesByOriginalNode.Add(selectedNodeView.Node, newNode);
                    
                    data.SelectionCenter += newNode.Position.position;
                    numSelectedNodes++;
                }
            }

            foreach (var selectedGroupNodeView in selection.GroupNodeViews)
            {
                var originalGroupNode = selectedGroupNodeView.GroupNode;
                var copyGroupNode = new GroupNode(originalGroupNode.Title);
                copyGroupNode.Position = originalGroupNode.Position;

                foreach (var originalNode in originalGroupNode.Nodes)
                {
                    if (!copyNodesByOriginalNode.ContainsKey(originalNode)) continue;
                    
                    var copyNode = copyNodesByOriginalNode[originalNode];
                    copyGroupNode.Add(copyNode);
                }
                
                foreach (var originalReferenceNode in originalGroupNode.ReferenceNodes)
                {
                    if (!referenceNodesByOriginalNode.ContainsKey(originalReferenceNode)) continue;
                    
                    var copyReferenceNode = referenceNodesByOriginalNode[originalReferenceNode];
                    copyGroupNode.Add(copyReferenceNode);
                }

                data.GroupNodes.Add(copyGroupNode);
            }

            data.SelectionCenter /= numSelectedNodes;
            
            foreach (var selectedEdge in selection.Edges)
            {
                var inputNode = selectedEdge.input.node;
                var outputNode = selectedEdge.output.node;
                
                if (!selection.ScriptNodeViews.Contains(inputNode) || 
                    !selection.ScriptNodeViews.Contains(outputNode)) continue;

                var consumerNode = (IConsumerNode) copyNodesByOriginalView[inputNode];

                ReferenceNode referenceNode = null;
                IProviderNode providerNode = null;
                if (referenceNodesByOriginalView.ContainsKey(outputNode))
                {
                    referenceNode = referenceNodesByOriginalView[outputNode];
                    providerNode = referenceNode.ProviderNode;
                }
                else
                {
                    providerNode = (IProviderNode) copyNodesByOriginalView[outputNode];
                }
                

                var inPortName = selectedEdge.input.portName;
                var outPortName = selectedEdge.output.portName;

                data.Connections.Add((consumerNode, inPortName, providerNode, outPortName, referenceNode));
            }

            return data;
        }

        private void PasteSelection(Vector2 offset, CopyData data)
        {
            graphView.ClearSelection();
            newSelectionQueue.Clear();
            
            var factory = new NodeFactory(graphView);
            var duplicator = new NodeDuplicator(factory);

            var pasteNodeByCopyNode = new Dictionary<IScriptNode, IScriptNode>();
            var pasteNodeByCopyNodeReferences = new Dictionary<ReferenceNode, ReferenceNode>();
            
            foreach (var copyReferenceNode in data.ReferenceNodes)
            {
                var newReferenceNode = new ReferenceNode(copyReferenceNode.ProviderNode);
                var position = copyReferenceNode.Position.position + offset;
                graphView.AddNewReferenceNode(newReferenceNode, position);
                graphView.AddToSelection(graphView.GetReferenceNodeView(newReferenceNode));
                
                pasteNodeByCopyNodeReferences.Add(copyReferenceNode, newReferenceNode);
            }
            
            foreach (var copyScriptNode in data.ScriptNodes)
            {
                var newNode = duplicator.CreateCopy(copyScriptNode);
                var position = copyScriptNode.Position.position + offset;
                graphView.AddNewNode(newNode, position, false);
                graphView.AddToSelection(graphView.GetView(newNode));
                
                pasteNodeByCopyNode.Add(copyScriptNode, newNode);
            }

            foreach (var copyConnection in data.Connections)
            {
                var copyConsumerNode = copyConnection.Item1;
                var inPortName = copyConnection.Item2;
                var copyProviderNode = copyConnection.Item3;
                var outPortName = copyConnection.Item4;
                var copyReferenceNode = copyConnection.Item5;

                var pasteConsumerNode = (IConsumerNode) pasteNodeByCopyNode[copyConsumerNode];

                ReferenceNode pasteReferenceNode = null;
                IProviderNode pasteProviderNode;
                if (copyReferenceNode != null)
                {
                    pasteReferenceNode = pasteNodeByCopyNodeReferences[copyReferenceNode];
                    pasteProviderNode = pasteReferenceNode.ProviderNode;
                }
                else
                {
                    pasteProviderNode = (IProviderNode) pasteNodeByCopyNode[copyProviderNode];
                }

                var pasteInPort = pasteConsumerNode.GetInPort(inPortName);
                var pasteOutPort = pasteProviderNode.GetOutPort(outPortName);

                pasteInPort.Connect(pasteOutPort);
                var edge = graphView.Connect(pasteInPort, pasteOutPort, pasteReferenceNode);

                newSelectionQueue.Add(edge);
            }
            
            foreach (var copyGroupNode in data.GroupNodes)
            {
                var newGroupNode = new GroupNode(copyGroupNode.Title);
                foreach (var copyNode in copyGroupNode.Nodes)
                {
                    var pasteNode = pasteNodeByCopyNode[copyNode];
                    newGroupNode.Add(pasteNode);
                }

                foreach (var copyReferenceNode in copyGroupNode.ReferenceNodes)
                {
                    var pasteReferenceNode = pasteNodeByCopyNodeReferences[copyReferenceNode];
                    newGroupNode.Add(pasteReferenceNode);
                }

                var position = copyGroupNode.Position.position + offset;
                
                graphView.AddNewGroupNode(newGroupNode, position);

                newSelectionQueue.Add(graphView.GetGroupView(newGroupNode));
            }

            QueueNewSelection();
            
            EditorUtility.SetDirty(graphView.Graph);
        }
        
        private async void QueueNewSelection()
        {
            await Task.Delay(1);    // Wait a bit until the group node view has been initialized before adding it to the selection
            
            foreach (var selectable in newSelectionQueue)
            {
                graphView.AddToSelection(selectable);
            }
        }
    }
}