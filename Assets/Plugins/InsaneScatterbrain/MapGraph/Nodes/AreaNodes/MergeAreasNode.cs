using System;
using System.Collections.Generic;
using InsaneScatterbrain.ScriptGraph;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Merges two sets of areas into one. Any overlapping areas will be merged into a single area.
    /// </summary>
    [ScriptNode("Merge Areas Node", "Areas"), Serializable]
    public class MergeAreasNode : ProcessorNode
    {
        [InPort("Areas A" ,typeof(Area[]), true), SerializeReference] 
        private InPort areasAIn = null;
        
        [InPort("Areas B" ,typeof(Area[]), true), SerializeReference] 
        private InPort areasBIn = null;
        
        [InPort("Connect Diagonals?", typeof(bool)), SerializeReference] 
        private InPort connectDiagonalsIn = null;


        [OutPort("Merged Areas" ,typeof(Area[])), SerializeReference] 
        private OutPort areasOut = null;
        
        private AreaExtractor areaExtractor;
#if UNITY_EDITOR
        public IEnumerable<Area> MergedAreas => areaExtractor.Areas;
#endif

        protected override void OnProcess()
        {
            var areasA = areasAIn.Get<Area[]>();
            var areasB = areasBIn.Get<Area[]>();
            var connectDiagonals = connectDiagonalsIn.Get<bool>();

            var areas = new List<Area>(areasA);
            areas.AddRange(areasB);

            var width = 0;
            var height = 0;
            foreach (var area in areas)
            {
                foreach (var point in area.Points)
                {
                    if (point.x >= width)
                    {
                        width = point.x + 1;
                    }

                    if (point.y >= height)
                    {
                        height = point.y + 1;
                    }
                }
            }

            var textureData = new TextureData(width, height);
            textureData.DrawAreas(areasA, Color.black);
            textureData.DrawAreas(areasB, Color.black);

            areaExtractor = new AreaExtractor()
            {
                ColorToExtract = Color.black,
                ConnectDiagonals = connectDiagonals
            };
            
            areaExtractor.ExtractAreas(textureData);

            areasOut.Set(() => areaExtractor.Areas);
        }
        
        public MergeAreasNode(ScriptGraphGraph graph) : base(graph)
        {
        }
    }
}