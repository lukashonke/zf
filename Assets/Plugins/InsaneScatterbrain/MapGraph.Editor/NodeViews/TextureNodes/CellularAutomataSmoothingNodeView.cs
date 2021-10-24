using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(CellularAutomataSmoothingNode))]
    public class CellularAutomataSmoothingNodeView : ScriptNodeView
    {
        public CellularAutomataSmoothingNodeView(CellularAutomataSmoothingNode node, ScriptGraphView graphView) : base(node, graphView)
        {
            var previewImage = this.AddPreviewImage();
            node.ProcessingCompleted += () => this.UpdatePreviewImage(previewImage, node.TextureData.ToTexture2D());
        }
    }
}