using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(RandomlyStampTilemapsNode))]
    public class RandomlyStampTilemapsNodeView : ScriptNodeView
    {
        public RandomlyStampTilemapsNodeView(RandomlyStampTilemapsNode node, ScriptGraphView graphView) : base(node, graphView)
        {
            var previewImage = this.AddPreviewImage();
            node.ProcessingCompleted += () => this.UpdatePreviewImage(previewImage, node.TextureData.ToTexture2D());
        }
    }
}