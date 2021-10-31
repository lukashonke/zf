using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(DrawManhattanConnectionsNode))]
    public class DrawManhattanConnectionsNodeView : ScriptNodeView
    {
        public DrawManhattanConnectionsNodeView(DrawManhattanConnectionsNode node, ScriptGraphView graphView) : base(node, graphView)
        {
            var previewImage = this.AddPreviewImage();
            node.ProcessingCompleted += () => this.UpdatePreviewImage(previewImage, node.TextureData.ToTexture2D());
        }
    }
}