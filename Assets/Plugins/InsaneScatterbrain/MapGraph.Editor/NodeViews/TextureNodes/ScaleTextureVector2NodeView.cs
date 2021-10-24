using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(ScaleTextureVector2Node))]
    public class ScaleTextureVector2NodeView : ScriptNodeView
    {
        public ScaleTextureVector2NodeView(ScaleTextureVector2Node node, ScriptGraphView graphView) : base(node, graphView)
        {
            var previewImage = this.AddPreviewImage();
            node.ProcessingCompleted += () => this.UpdatePreviewImage(previewImage, node.TextureData.ToTexture2D());
        }
    }
}