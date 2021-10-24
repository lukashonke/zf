using QuikGraph;

namespace InsaneScatterbrain.MapGraph
{
    public class AreaGraphEdge : Edge<Area>
    {
        public AreaGraphEdge(Area source, Area target) : base(source, target) { }
    }
}