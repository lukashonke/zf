using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(DrawConnectionsBiasedRandomWalkNode))]
    public class DrawConnectionsBiasedRandomWalkNodeView : ScriptNodeView
    {
        public DrawConnectionsBiasedRandomWalkNodeView(DrawConnectionsBiasedRandomWalkNode node, ScriptGraphView graphView) : base(node, graphView)
        {
            var previewImage = this.AddPreviewImage();
            node.ProcessingCompleted += () => this.UpdatePreviewImage(previewImage, node.TextureData.ToTexture2D());
        }
    }
}