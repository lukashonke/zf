using System;
using System.Collections.Generic;
using InsaneScatterbrain.Threading;
using UnityEngine;
using Random = System.Random;
#if UNITY_EDITOR
using System.Diagnostics;
#endif

namespace InsaneScatterbrain.ScriptGraph
{
    /// <summary>
    /// Interface for any node that can be used to process something. It can either consume or provide data or both.
    /// </summary>
    [Serializable]
    public abstract class ProcessorNode : ScriptNode, IProcessorNode
    {
#if UNITY_EDITOR
        private Stopwatch nodeTimer;

        /// <inheritdoc cref="IProcessorNode.LatestExecutionTime"/>
        public long LatestExecutionTime => nodeTimer?.ElapsedMilliseconds ?? -1;
#endif
        
        /// <inheritdoc cref="IProcessorNode.ProcessingCompleted"/>
        public event Action ProcessingCompleted;

        [SerializeReference] private ProcessorProviderNode providerNode;
        [SerializeReference] private ProcessorConsumerNode consumerNode;

        /// <summary>
        /// Gets the instance of random used for processing this node.
        /// </summary>
        public Random Rng => Graph.Processor.Rng;

        protected ProcessorNode(ScriptGraphGraph graph) : base(graph)
        {
            providerNode = new ProcessorProviderNode(this, graph);
            consumerNode = new ProcessorConsumerNode(this, graph);
        }
        
        /// <summary>
        /// Executes OnProcess.
        /// </summary>
        public void Process()
        {
#if UNITY_EDITOR
            if (nodeTimer == null)
            {
                nodeTimer = new Stopwatch();
            }
            
            nodeTimer.Restart();
#endif

            OnProcess();

#if UNITY_EDITOR
            nodeTimer.Stop();
#endif
            MainThread.Execute(() => ProcessingCompleted?.Invoke(), false);
        }
        
        /// <inheritdoc cref="IProcessorNode.OutPorts"/>
        public IReadOnlyCollection<OutPort> OutPorts => providerNode.OutPorts;

        /// <inheritdoc cref="IProcessorNode.GetOutPort"/>
        public OutPort GetOutPort(string name)
        {
            return providerNode.GetOutPort(name);
        }

        /// <inheritdoc cref="IProcessorNode.OnInPortAdded"/>
        public event Action<InPort> OnInPortAdded
        {
            add => consumerNode.OnInPortAdded += value;
            remove => consumerNode.OnInPortAdded -= value;
        }
        
        /// <inheritdoc cref="IProcessorNode.OnInPortRemoved"/>
        public event Action<InPort> OnInPortRemoved
        {
            add => consumerNode.OnInPortRemoved += value;
            remove => consumerNode.OnInPortRemoved -= value;
        }
        
        /// <inheritdoc cref="IProcessorNode.OnInPortRenamed"/>
        public event Action<InPort, string, string> OnInPortRenamed
        {
            add => consumerNode.OnInPortRenamed += value;
            remove => consumerNode.OnInPortRenamed -= value;
        }
        
        /// <inheritdoc cref="IProcessorNode.OnInPortMoved"/>
        public event Action<InPort, int> OnInPortMoved
        {
            add => consumerNode.OnInPortMoved += value;
            remove => consumerNode.OnInPortMoved -= value;
        }
        
        /// <inheritdoc cref="IProcessorNode.OnOutPortAdded"/>
        public event Action<OutPort> OnOutPortAdded
        {
            add => providerNode.OnOutPortAdded += value;
            remove => providerNode.OnOutPortAdded -= value;
        }
        
        /// <inheritdoc cref="IProcessorNode.OnInPortRemoved"/>
        public event Action<OutPort> OnOutPortRemoved
        {
            add => providerNode.OnOutPortRemoved += value;
            remove => providerNode.OnOutPortRemoved -= value;
        }

        /// <inheritdoc cref="IProcessorNode.OnOutPortRenamed"/>
        public event Action<OutPort, string, string> OnOutPortRenamed
        {
            add => providerNode.OnOutPortRenamed += value;
            remove => providerNode.OnOutPortRenamed -= value;
        }

        /// <inheritdoc cref="IProcessorNode.OnOutPortMoved"/>
        public event Action<OutPort, int> OnOutPortMoved
        {
            add => providerNode.OnOutPortMoved += value;
            remove => providerNode.OnOutPortMoved -= value;
        }

        /// <inheritdoc cref="IProcessorNode.InPorts"/>
        public IReadOnlyCollection<InPort> InPorts => consumerNode.InPorts;

        /// <inheritdoc cref="IProcessorNode.GetInPort"/>
        public InPort GetInPort(string name)
        {
            return consumerNode.GetInPort(name);
        }
        
        /// <inheritdoc cref="ProviderNode.AddOut"/>
        protected OutPort AddOut<T>(string name)
        {
            // Add an out port, but make this node the owner instead of the provider node, as that's just basically a
            // stub to allow for multiple inheritance.
            return providerNode.AddOut<T>(name, this);
        }

        /// <inheritdoc cref="ProviderNode.AddOut"/>
        protected OutPort AddOut(string name, Type type)
        {
            // Add an out port, but make this node the owner instead of the provider node, as that's just basically a
            // stub to allow for multiple inheritance.
            return providerNode.AddOut(name, type, this);
        }
        
        /// <inheritdoc cref="ConsumerNode.AddIn"/>
        protected InPort AddIn<T>(string name)
        {
            // Add an in port, but make this node the owner instead of the consumer node, as that's just basically a
            // stub to allow for multiple inheritance.
            return consumerNode.AddIn<T>(name, this);
        }
        
        /// <inheritdoc cref="ConsumerNode.AddIn"/>
        protected InPort AddIn(string name, Type type)
        {
            // Add an in port, but make this node the owner instead of the consumer node, as that's just basically a
            // stub to allow for multiple inheritance.
            return consumerNode.AddIn(name, type, this);
        }

        /// <inheritdoc cref="IConsumerNode.RemoveIn"/>
        public void RemoveIn(string name) => consumerNode.RemoveIn(name);
        
        /// <inheritdoc cref="IConsumerNode.RenameIn"/>
        public void RenameIn(string oldName, string newName) => consumerNode.RenameIn(oldName, newName);
        
        /// <inheritdoc cref="IConsumerNode.MoveIn"/>
        public void MoveIn(int oldIndex, int newIndex) => consumerNode.MoveIn(oldIndex, newIndex);

        /// <inheritdoc cref="IProviderNode.RemoveOut"/>
        public void RemoveOut(string name) => providerNode.RemoveOut(name);
        
        /// <inheritdoc cref="IProviderNode.RenameOut"/>
        public void RenameOut(string oldName, string newName) => providerNode.RenameOut(oldName, newName);
        
        /// <inheritdoc cref="IProviderNode.MoveOut"/>
        public void MoveOut(int oldIndex, int newIndex) => providerNode.MoveOut(oldIndex, newIndex);
        
        /// <inheritdoc cref="IProcessorNode.OnLoadOutputPorts"/>
        public virtual void OnLoadOutputPorts()
        {
            providerNode.Parent = this;
            providerNode.OnLoadOutputPortsBase();
        }
        
        /// <inheritdoc cref="IProcessorNode.OnLoadInputPorts"/>
        public virtual void OnLoadInputPorts()
        {
            consumerNode.Parent = this;
            consumerNode.OnLoadInputPortsBase();
        }

        public void ClearPorts()
        {
            consumerNode.ClearPorts();
            providerNode.ClearPorts();
        }

        #region Abstract
        /// <inheritdoc cref="IProcessorNode.OnLoadInputPorts"/>

        /// <summary>
        /// Contains all the processing logic of this node. Called by Process.
        /// </summary>
        protected abstract void OnProcess();
        #endregion

        #region Subnodes
        /// <summary>
        /// Used to make ProcessorNode basically inherit from both provider node and consumer node.
        /// </summary>
        [Serializable]
        private class ProcessorProviderNode : ProviderNode
        {
            private ProcessorNode parent;
            
            public ProcessorNode Parent
            {
                get => parent;
                set => parent = value;
            }
            
            public ProcessorProviderNode(ProcessorNode parent, ScriptGraphGraph graph) : base(graph)
            {
                this.parent = parent;
            }

            public override void OnLoadOutputPorts()
            {
                parent.OnLoadOutputPorts();
            }
            
            public void OnLoadOutputPortsBase()
            {
                base.OnLoadOutputPorts();
            }

            protected override IProviderNode Node => parent; 
        }

        /// <summary>
        /// Used to make ProcessorNode basically inherit from both provider node and consumer node.
        /// </summary>
        [Serializable]
        private class ProcessorConsumerNode : ConsumerNode
        {
            private ProcessorNode parent;

            public ProcessorNode Parent
            {
                get => parent;
                set => parent = value; 
            }

            public ProcessorConsumerNode(ProcessorNode parent, ScriptGraphGraph graph) : base(graph)
            {
                this.parent = parent;
            }

            public override void OnLoadInputPorts()
            {
                parent.OnLoadInputPorts();
            }

            public void OnLoadInputPortsBase()
            {
                base.OnLoadInputPorts();
            }

            protected override IConsumerNode Node => parent;
        }
        #endregion
    }
} 