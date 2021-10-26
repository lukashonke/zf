using System;
using InsaneScatterbrain.Services;
using UnityEngine;

namespace InsaneScatterbrain.MapGraph
{
    /// <summary>
    /// Contains texture data. This is used to be able to manipulate texture data without requiring access to the
    /// Unity API, which is not possible on any thread that is not the main thread.
    /// </summary>
    public class TextureData
    {
        /// <summary>
        /// Gets the texture width.
        /// </summary>
        public int Width { get; private set; }
        
        /// <summary>
        /// Gets the texture height.
        /// </summary>
        public int Height { get; private set; }
        
        /// <summary>
        /// Gets/Sets the color data.
        /// </summary>
        public Color32[] Colors;

        /// <summary>
        /// Creates new texture data.
        /// </summary>
        /// <param name="width">The width.</param>
        /// <param name="height">The height.</param>
        public TextureData(int width, int height)
        {
            Width = width;
            Height = height;
            Colors = new Color32[width * height];
        }

        /// <summary>
        /// Resizes the texture to the given size.
        /// </summary>
        /// <param name="width">The new width.</param>
        /// <param name="height">The new height.</param>
        public void Resize(int width, int height)
        {
            var oldWidth = Width;
            var oldHeight = Height;
            var oldColors = Colors;
            
            Width = width;
            Height = height;

            Colors = new Color32[width * height];

            var smallestWidth = Mathf.Min(oldWidth, width);
            var smallestHeight = Mathf.Min(oldHeight, height);

            for (var x = 0; x < smallestWidth; ++x)
            for (var y = 0; y < smallestHeight; ++y)
            {
                var i = y * width + x;
                var oldIndex = y * oldWidth + x;
                Colors[i] = oldColors[oldIndex];
            }
        }
        
        /// <summary>
        /// Creates a new instance of this texture data.
        /// </summary>
        /// <returns>A clone of this texture data</returns>
        public TextureData Clone()
        {
            var clone = new TextureData(Width, Height);
            Array.Copy(Colors, clone.Colors, Colors.Length);
            return clone;
        }

        /// <summary>
        /// Creates a new texture from the texture data.
        /// </summary>
        /// <returns>The new texture.</returns>
        public Texture2D ToTexture2D()
        {
            var texture = Texture2DFactory.CreateDefault(Width, Height);
            texture.SetPixels32(Colors);
            texture.Apply();
            return texture;
        }

        /// <summary>
        /// Creates texture data from texture.
        /// </summary>
        /// <param name="texture">The texture.</param>
        /// <returns>The new texture data.</returns>
        public static TextureData CreateFromTexture(Texture2D texture)
        {;
            return new TextureData(texture.width, texture.height)
            {
                Colors = texture.GetPixels32()
            };
        }
    }
}