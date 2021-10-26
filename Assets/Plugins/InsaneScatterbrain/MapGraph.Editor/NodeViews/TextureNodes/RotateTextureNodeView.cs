using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(RotateTextureNode))]
    public class RotateTextureNodeView : ScriptNodeView
    {
        public RotateTextureNodeView(RotateTextureNode node, ScriptGraphView graphView) : base(node, graphView)
        {
            var previewImage = this.AddPreviewImage();
            node.ProcessingCompleted += () => this.UpdatePreviewImage(previewImage, node.TextureData.ToTexture2D());
        }
    }
}