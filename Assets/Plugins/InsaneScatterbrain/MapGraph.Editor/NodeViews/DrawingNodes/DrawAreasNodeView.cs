using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(DrawAreasNode))]
    public class DrawAreasNodeView : ScriptNodeView
    {
        public DrawAreasNodeView(DrawAreasNode node, ScriptGraphView graphView) : base(node, graphView)
        {
            var previewImage = this.AddPreviewImage();
            node.ProcessingCompleted += () =>
            {
                this.UpdatePreviewImage(previewImage, node.TextureData.ToTexture2D());
            };
        }
    }
}