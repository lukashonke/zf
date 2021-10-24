using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(DrawBorderNode))]
    public class DrawBorderNodeView : ScriptNodeView
    {
        public DrawBorderNodeView(DrawBorderNode node, ScriptGraphView graphView) : base(node, graphView)
        {
            var previewImage = this.AddPreviewImage();
            node.ProcessingCompleted += () =>
            {
                this.UpdatePreviewImage(previewImage, node.TextureData.ToTexture2D());
            };
        }
    }
}