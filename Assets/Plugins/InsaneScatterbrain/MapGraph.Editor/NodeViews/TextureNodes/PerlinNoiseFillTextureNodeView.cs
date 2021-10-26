using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(PerlinNoiseFillTextureNode))]
    public class PerlinNoiseFillTextureNodeView : ScriptNodeView
    {
        public PerlinNoiseFillTextureNodeView(PerlinNoiseFillTextureNode fillTextureNode, ScriptGraphView graphView) : base(fillTextureNode, graphView)
        {
            var previewImage = this.AddPreviewImage();
            fillTextureNode.ProcessingCompleted += () => this.UpdatePreviewImage(previewImage, fillTextureNode.TextureData.ToTexture2D());
        }
    }
}