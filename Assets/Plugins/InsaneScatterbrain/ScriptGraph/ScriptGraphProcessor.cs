using System;
using System.Collections.Generic;
using System.Threading;
using InsaneScatterbrain.Services;
using InsaneScatterbrain.Threading;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Random = System.Random;

namespace InsaneScatterbrain.ScriptGraph
{
    /// <summary>
    /// This class processes the processor nodes in the correct order.
    /// </summary>
    [Serializable]
    public class ScriptGraphProcessor
    {
        /// <summary>
        /// Global event that's called each time a script graph is about to be processed by any script graph processor.
        /// </summary>
        public static event Action<ScriptGraphProcessor> OnProcess;
        
        /// <summary>
        /// Global event that's called each time processing a node fails.
        /// </summary>
        public static event Action<ScriptGraphProcessor, IScriptNode> OnProcessFailed;
        
        [SerializeField] private ScriptGraphGraph graph;
        
        /// <summary>
        /// Gets/sets the graph to process.
        /// </summary>
        public ScriptGraphGraph Graph
        {
            get => graph;
            set => graph = value;
        }

        [SerializeField] private int seed;
        
        /// <summary>
        /// Gets/sets the RNG seed.
        /// </summary>
        public int Seed
        {
            get => seed;
            set => seed = value;
        }

        [SerializeField] private bool isSeedRandom = true;
        
        /// <summary>
        /// Gets/sets whether a random RNG seed is used or the one set in seed property.
        /// </summary>
        public bool IsSeedRandom
        {
            get => isSeedRandom;
            set => isSeedRandom = value;
        }
        
        private ThreadLocal<Random> rng;
        /// <summary>
        /// Gets the RNG.
        /// </summary>
        public Random Rng => rng.Value;

        /// <summary>
        /// Gets the disposer.
        /// </summary>
        public Disposer Disposer { get; set; } = new Disposer();

        public bool AutoDispose { get; set; } = true;

        private readonly Dictionary<string, Func<object>> inParams = new Dictionary<string, Func<object>>();

        private readonly HashSet<string> unconnectedInParams = new HashSet<string>();

        private IScriptNode processingNode;

        [NonSerialized] private bool isProcessing;
        
        /// <summary>
        /// Gets whether the processor is currently processing a graph or not.
        /// </summary>
        public bool IsProcessing => isProcessing;

        /// <summary>
        /// Prepares the graph's nodes for processing by making sure the ports are loaded.
        /// </summary>
        private void InitializeGraph()
        {
            foreach (var node in graph.Nodes)
            {
                if (node is IConsumerNode consumerNode)
                {
                    consumerNode.OnLoadInputPorts();
                }

                if (node is IProviderNode providerNode)
                {
                    providerNode.OnLoadOutputPorts();
                }
            }
        }

        private void InvokeProcessFailedOnError(string condition, string trace, LogType type)
        {
            if (type != LogType.Error || processingNode == null) return;
            
            // Unregister this before invoking, in case an OnProcessFailed subscriber will
            // call Debug.LogError that would cause infinite recursion. 
            Application.logMessageReceived -= InvokeProcessFailedOnError;
            
            OnProcessFailed?.Invoke(this, processingNode);
            Application.logMessageReceived += InvokeProcessFailedOnError;
        }

        /// <summary>
        /// Processes the given graph.
        /// </summary>
        /// <param name="graphToProcess">The graph to process.</param>
        /// <returns>The values for each output parameter.</returns>
        /// <exception cref="InvalidOperationException">InvalidOperationException is thrown if the graph is already processing.</exception>
        public Dictionary<string, object> Process(ScriptGraphGraph graphToProcess) 
        {
            if (IsProcessing)
            {
                throw new InvalidOperationException("Graph processor is already processing.");
            }

            try
            {
                Application.logMessageReceived += InvokeProcessFailedOnError;
                
                isProcessing = true;

                // And sort the nodes so the processor nodes get processed in the right order.
                graph = graphToProcess;
                graph.Sort();
                
                // Initialize the graph.
                InitializeGraph();

                // Bind the input parameters to their respective out ports.
                PrepareInputParams();
                
                rng = isSeedRandom 
                    ? new ThreadLocal<Random>(() => new Random()) 
                    : new ThreadLocal<Random>(() => new Random(seed));

                graph.Processor = this;
                
                OnProcess?.Invoke(this);
                foreach (var node in graph.SortedProcessorNodes)
                {
                    try
                    {
                        processingNode = node;
                        node.Process();
                        processingNode = null;
                    }
                    catch (Exception)
                    {
                        OnProcessFailed?.Invoke(this, node);
                        throw;
                    }
                }

                graph.Processor = null;

                // Destroy the temporary components. Needs to be done on the main thread, because it requires the Unity API.
                MainThread.Execute(ScriptGraphComponents.Clear);

                // Get the values for the output parameters from the output nodes.
                var output = PrepareOutput();

                return output;
            }
            finally
            {
                Application.logMessageReceived -= InvokeProcessFailedOnError;
                
                if (AutoDispose) Disposer.Dispose();
                
                isProcessing = false;
            }
        }

        /// <summary>
        /// Binds the input parameters to their respective out ports.
        /// </summary>
        private void PrepareInputParams()
        {
            foreach (var input in graph.InputNodes)
            {
                if (unconnectedInParams.Contains(input.InputParameterId))
                {
                    input.OutPort.Set(null);
                    input.OutPort.IsFlaggedUnconnected = true;
                    continue;
                }
                
                if (!inParams.ContainsKey(input.InputParameterId))
                {
                    var inputParameterName = graph.InputParameters.GetName(input.InputParameterId);
                    Debug.LogWarning($"No value bound to input: {inputParameterName}");
                    continue;
                }
                
                input.OutPort.Set(inParams[input.InputParameterId]);
                input.OutPort.IsFlaggedUnconnected = false;
            }
        }

        /// <summary>
        /// Get the values for the output parameters from the output nodes.
        /// </summary>
        /// <returns>The output parameter values.</returns>
        private Dictionary<string, object> PrepareOutput()
        {
            var outputValues = new Dictionary<string, object>();
            
            foreach (var output in graph.OutputNodes)
            {
                foreach (var inPort in output.InPorts)
                {
                    var name = graph.OutputParameters.GetName(output.OutputParameterId);
                    outputValues[name] = inPort.Get();
                }
            }

            return outputValues;
        }

        /// <inheritdoc cref="In"/>
        public void In<T>(string name, Func<T> value)
        {
            inParams[name] = () => value;
        }

        /// <summary>
        /// Set input providers for the given input parameter.
        /// </summary>
        /// <param name="name">The parameter name.</param>
        /// <param name="value">Input provider.</param>
        public void In(string name, Func<object> value)
        {
            inParams[name] = value;
            unconnectedInParams.Remove(name);
        }

        /// <summary>
        /// Flags the given in parameter as unconnected.
        /// </summary>
        /// <param name="id">The input parameters ID.</param>
        public void FlagInUnconnected(string id)
        {
            unconnectedInParams.Add(id);
        }
    }
}