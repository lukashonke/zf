using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(WaveformFunctionCollapseNode))]
    public class WaveformFunctionCollapseNodeView : ScriptNodeView
    {
        public WaveformFunctionCollapseNodeView(WaveformFunctionCollapseNode node, ScriptGraphView graphView) : base(node, graphView)
        {
            var previewImage = this.AddPreviewImage();
            node.ProcessingCompleted += () => this.UpdatePreviewImage(previewImage, node.TextureData.ToTexture2D());
        }
    }
}