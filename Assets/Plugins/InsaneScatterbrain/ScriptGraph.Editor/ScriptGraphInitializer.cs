using System.Collections.Generic;
using InsaneScatterbrain.Editor.Services;
using UnityEditor;

namespace InsaneScatterbrain.ScriptGraph.Editor
{
    /// <summary>
    /// The ScriptGraphInitialize is run on load to run maintenance jobs on the existing script graphs, in case
    /// things have changed. For example, it removes nodes and ports that no longer exist.
    /// </summary>
    [InitializeOnLoad]
    public static class ScriptGraphInitializer
    {
        private static readonly HashSet<string> InactiveInPortNames;
        private static readonly HashSet<string> InactiveOutPortNames;
        
        static ScriptGraphInitializer()
        {
            InactiveInPortNames = new HashSet<string>();
            InactiveOutPortNames = new HashSet<string>();
            
            // Find all the existing script graphs.
            var graphs = Assets.Find<ScriptGraphGraph>();
            
            var removeNodes = new List<IScriptNode>();
            
            // Check all the graphs for deleted things.
            foreach (var graph in graphs) 
            {
                removeNodes.Clear();
                foreach (var node in graph.Nodes)
                {
                    // If the node is considered to be null, it's no longer valid and can be removed entirely.
                    if (node == null)
                    {
                        removeNodes.Add(node);
                        continue;
                    }
                    
                    // If this node has any in ports, remove any that no longer exist.
                    if (node is IConsumerNode consumerNode)
                    {
                        // Add all the ports to the inactive set.
                        InactiveInPortNames.Clear();
                        foreach (var inPort in consumerNode.InPorts)
                        {
                            InactiveInPortNames.Add(inPort.Name);
                        }
                        
                        // Now load all the ports for that node and remove any port that is loaded from the inactive
                        // port set. Any port that remains in that set, is no longer used and can be removed.
                        consumerNode.OnInPortAdded += RemoveInactiveInPort;
                        consumerNode.OnLoadInputPorts();
                        consumerNode.OnInPortAdded -= RemoveInactiveInPort; 
                        
                        foreach (var inactiveInPortName in InactiveInPortNames)
                        {
                            var inactiveInPort = consumerNode.GetInPort(inactiveInPortName);
                            inactiveInPort.Disconnect();    // Make sure the port is disconnected before removing it.
                            consumerNode.RemoveIn(inactiveInPortName); 
                        }
                    }
            
                    // If this node has any out ports, remove any that no longer exist.
                    if (node is IProviderNode providerNode)
                    {
                        // Add all the ports to the inactive set.
                        InactiveOutPortNames.Clear();
                        foreach (var outPort in providerNode.OutPorts)
                        {
                            InactiveOutPortNames.Add(outPort.Name); 
                        }
                        
                        // Now load all the ports for that node and remove any port that is loaded from the inactive
                        // port set. Any port that remains in that set, is no longer used and can be removed.
                        providerNode.OnOutPortAdded += RemoveInactiveOutPort;
                        providerNode.OnLoadOutputPorts();
                        providerNode.OnOutPortAdded -= RemoveInactiveOutPort;

                        foreach (var inactiveOutPortName in InactiveOutPortNames) 
                        {
                            var inactiveOutPort = providerNode.GetOutPort(inactiveOutPortName);
                            inactiveOutPort.DisconnectAll();    // Make sure the port is disconnected before removing it.
                            providerNode.RemoveOut(inactiveOutPortName); 
                        }
                    }
                }
                
                foreach (var removeNode in removeNodes)
                {
                    graph.Remove(removeNode);
                }
                
                EditorUtility.SetDirty(graph);
            }

            ScriptGraphDebugger.Initialize();
        }

        private static void RemoveInactiveInPort(InPort inPort)
        {
            InactiveInPortNames.Remove(inPort.Name);
        }
        
        private static void RemoveInactiveOutPort(OutPort outPort)
        {
            InactiveOutPortNames.Remove(outPort.Name);
        }
    }
}