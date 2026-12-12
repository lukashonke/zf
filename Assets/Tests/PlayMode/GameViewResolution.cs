using System;
using System.Reflection;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Sets the editor's Game view to a fixed resolution, so play mode renders and lays out the UI at a phone's pixel size.
/// Batch mode renders at 640 x 480 otherwise. Unity has no public API for it: this adds a fixed size to the current
/// platform's size list (once) and selects it through the GameView's internal size callback.
/// </summary>
public sealed class GameViewResolution : IDisposable
{
    readonly int previousIndex = -1;
#if UNITY_EDITOR
    readonly EditorWindow gameView;
    readonly MethodInfo select;
#endif

    public GameViewResolution(int width, int height)
    {
#if UNITY_EDITOR
        var editor = typeof(EditorWindow).Assembly;
        var sizesType = editor.GetType("UnityEditor.GameViewSizes");
        var sizeType = editor.GetType("UnityEditor.GameViewSize");
        var sizeKind = editor.GetType("UnityEditor.GameViewSizeType");
        var gameViewType = editor.GetType("UnityEditor.GameView");
        var sizes = typeof(ScriptableSingleton<>).MakeGenericType(sizesType).GetProperty("instance").GetValue(null);
        var group = sizesType.GetProperty("currentGroup").GetValue(sizes);
        var groupType = group.GetType();

        var count = (int) groupType.GetMethod("GetTotalCount").Invoke(group, null);
        var index = -1;
        for (var i = 0; i < count; i++)
        {
            var size = groupType.GetMethod("GetGameViewSize").Invoke(group, new object[] { i });
            if ((int) sizeType.GetProperty("width").GetValue(size) == width && (int) sizeType.GetProperty("height").GetValue(size) == height
                && sizeType.GetProperty("sizeType").GetValue(size).ToString() == "FixedResolution")
            {
                index = i;
            }
        }

        if (index < 0)
        {
            var size = sizeType.GetConstructor(new[] { sizeKind, typeof(int), typeof(int), typeof(string) })
                .Invoke(new object[] { Enum.Parse(sizeKind, "FixedResolution"), width, height, $"{width}x{height}" });
            groupType.GetMethod("AddCustomSize").Invoke(group, new[] { size });
            index = count;
        }

        gameView = EditorWindow.GetWindow(gameViewType, false, null, false);
        previousIndex = (int) gameViewType.GetProperty("selectedSizeIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(gameView);
        select = gameViewType.GetMethod("SizeSelectionCallback", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        select.Invoke(gameView, new object[] { index, null });
#endif
    }

    public void Dispose()
    {
#if UNITY_EDITOR
        if (gameView != null && previousIndex >= 0) select.Invoke(gameView, new object[] { previousIndex, null });
#endif
    }
}
