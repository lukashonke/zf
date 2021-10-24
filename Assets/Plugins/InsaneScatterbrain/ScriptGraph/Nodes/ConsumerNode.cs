using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using InsaneScatterbrain.Extensions;
using UnityEngine;

namespace InsaneScatterbrain.ScriptGraph
{
    /// <summary>
    /// The base node for any node that consumes (takes) data. In other words, any node that has one more in ports.
    /// </summary>
    [Serializable]
    public abstract class ConsumerNode : ScriptNode, IConsumerNode
    {
        [SerializeReference] private List<InPort> inPorts = new List<InPort>();
        
        /// <inheritdoc cref="IConsumerNode.InPorts"/>
        public IReadOnlyCollection<InPort> InPorts => inPorts.AsReadOnly();

        private Dictionary<string, InPort> inPortsByName;
        private Dictionary<string, InPort> InPortsByName
        {
            get
            {
                if (inPortsByName != null) return inPortsByName;

                // If the in ports have not been added by name, do it here.
                inPortsByName = new Dictionary<string, InPort>();
                foreach (var inPort in inPorts)
                {
                    inPortsByName.Add(inPort.Name, inPort);
                }

                return inPortsByName;
            }
            set => inPortsByName = value;
        }

        /// <inheritdoc cref="IConsumerNode.OnInPortAdded"/>
        public event Action<InPort> OnInPortAdded;
        
        /// <inheritdoc cref="IConsumerNode.OnInPortRemoved"/>
        public event Action<InPort> OnInPortRemoved;
        
        /// <inheritdoc cref="IConsumerNode.OnInPortRemoved"/>
        public event Action<InPort, string, string> OnInPortRenamed;

        /// <inheritdoc cref="IConsumerNode.OnInPortMoved"/>
        public event Action<InPort, int> OnInPortMoved;
        
        protected ConsumerNode(ScriptGraphGraph graph) : base(graph)
        {
        }

        /// <inheritdoc cref="IConsumerNode.GetInPort"/>
        public InPort GetInPort(string name)
        {
            return InPortsByName[name];
        }

        /// <summary>
        /// Adds an in port with the given name of the given type.
        /// </summary>
        /// <param name="name">The port's name.</param>
        /// <param name="type">The port's data type.</param>
        /// <param name="owner">
        /// The node that is marked as the owner. If this is null that will be this node
        /// (which is probably what you want).
        /// </param>
        /// <returns>The new in port.</returns>
        public InPort AddIn(string name, Type type, IScriptNode owner = null)
        {
            if (InPortsByName.ContainsKey(name))
            {
                var existingPort = InPortsByName[name];
                if (existingPort.Type == type)
                {
                    // Port already exists and the type matches. Re-add it to the list, to make sure the order is
                    // the same as how they are defined in OnLoadInputPorts.
                    inPorts.Remove(existingPort);
                    inPorts.Add(existingPort);
                    
                    // By default the port shouldn't require a connection.
                    existingPort.IsConnectionRequired = false;
                    
                    OnInPortAdded?.Invoke(existingPort);
                    return existingPort;
                }

                // Port already exists, but the type doesn't match, remove it, so a new one with the correct type can be added.
                InPortsByName.Remove(name);
                inPorts.Remove(existingPort);
            }
            
            if (owner == null) owner = Node;
            
            var inPort = InPort.Create(name, type, owner); 
            inPorts.Add(inPort);
            InPortsByName.Add(inPort.Name, inPort);

            OnInPortAdded?.Invoke(inPort);
            
            return inPort; 
        }
        
        /// <inheritdoc cref="AddIn"/>
        public InPort AddIn<T>(string name, IScriptNode owner = null)
        {
            return AddIn(name, typeof(T), owner);
        }
        
        /// <inheritdoc cref="IConsumerNode.RemoveIn"/>
        public void RemoveIn(string name)
        {
            var inPort = InPortsByName[name];
            inPort.Disconnect();
            inPorts.Remove(inPort);
            inPortsByName?.Remove(name);
            OnInPortRemoved?.Invoke(inPort);
        }

        /// <inheritdoc cref="IConsumerNode.RenameIn"/>
        public void RenameIn(string oldName, string newName)
        {
            var inPort = InPortsByName[oldName];
            inPort.Name = newName;
            inPortsByName?.Remove(oldName);
            InPortsByName.Add(newName, inPort);
            OnInPortRenamed?.Invoke(inPort, oldName, newName);
        }

        /// <inheritdoc cref="IConsumerNode.MoveIn"/>
        public void MoveIn(int oldIndex, int newIndex)
        {
            var inPort = inPorts[oldIndex];
            inPorts.RemoveAt(oldIndex);
            inPorts.Insert(newIndex, inPort);
            OnInPortMoved?.Invoke(inPort, newIndex);
        }
        
        public void ClearPorts()
        {
            var names = InPortsByName.Keys.ToList();
            foreach (var name in names)
            {
                RemoveIn(name);
            }
        }

        /// <inheritdoc cref="IConsumerNode.OnLoadInputPorts"/>
        public virtual void OnLoadInputPorts()
        {
            var inPortFields = Node.GetType().GetAllPrivateFields()
                .Where(field => typeof(InPort).IsAssignableFrom(field.FieldType));
            
            foreach (var field in inPortFields)
            {
                var inPortAttribute = field.GetAttribute<InPortAttribute>();
                
                if (inPortAttribute == null) continue;
                
                var port = AddIn(inPortAttribute.Name, inPortAttribute.Type);
                port.IsConnectionRequired = inPortAttribute.IsConnectionRequired; 
                field.SetValue(Node, port);  
            }
        }

        /// <summary>
        /// In case of proxy classes (such as ProcessorNode uses) it's useful to explicitly set the node's type.
        /// </summary>
        protected virtual IConsumerNode Node => this;
    }
}