using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(ReplaceColorNode))]
    public class ReplaceColorNodeView : ScriptNodeView
    {
        public ReplaceColorNodeView(ReplaceColorNode node, ScriptGraphView graphView) : base(node, graphView)
        {
            var previewImage = this.AddPreviewImage();
            node.ProcessingCompleted += () =>
            {
                this.UpdatePreviewImage(previewImage, node.TextureData.ToTexture2D());
            };
        }
    }
}