using InsaneScatterbrain.ScriptGraph.Editor;

namespace InsaneScatterbrain.MapGraph.Editor
{
    [ScriptNodeView(typeof(DrawNoiseThresholdNode))]
    public class DrawNoiseThresholdNodeView : ScriptNodeView
    {
        public DrawNoiseThresholdNodeView(DrawNoiseThresholdNode drawNoiseThresholdNode, ScriptGraphView graphView) : base(drawNoiseThresholdNode, graphView)
        {
            var previewImage = this.AddPreviewImage();
            drawNoiseThresholdNode.ProcessingCompleted += () => this.UpdatePreviewImage(previewImage, drawNoiseThresholdNode.TextureData.ToTexture2D());
        }
    }
}