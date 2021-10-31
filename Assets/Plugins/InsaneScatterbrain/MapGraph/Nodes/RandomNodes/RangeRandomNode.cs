using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Base class for nodes that return a random value, between a given min. and max. value.
    /// </summary>
    /// <typeparam name="T">Type of random value.</typeparam>
    public abstract class RangeRandomNode<T> : RandomNode<T>
    {
        [SerializeReference] private InPort minValueIn;
        [SerializeReference] private InPort maxValueIn;
        
        private T minValue;
        private T maxValue;

        public override void OnLoadInputPorts()
        {
            minValueIn = AddIn<T>("Min.");
            maxValueIn = AddIn<T>("Max.");
            base.OnLoadInputPorts();
        }

        protected override void OnProcess()
        {
            minValue = minValueIn.Get<T>();
            maxValue = maxValueIn.Get<T>();
            base.OnProcess();
        }

        protected override T GetRandomValue() => GetRandomValue(minValue, maxValue);

        protected abstract T GetRandomValue(T minValue, T maxValue);
        
                
        protected RangeRandomNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}