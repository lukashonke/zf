using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Util;
using ProceduralToolkit;
using ProceduralToolkit.FastNoiseLib;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono
{
    [ExecuteAlways]
    public class MapGenerator : SerializedMonoBehaviour
    {
        public int width = 172;
        public int height = 130;

        public RawImage image;
        Texture2D texture;
        Color[] pixels;

        void OnEnable()
        {
            image = GetComponentInChildren<RawImage>();
        }

        [Button]
        public void Generate()
        {
            texture = PTUtils.CreateTexture(width, height, Color.clear);

            pixels = new Color[width*height];
            image.texture = texture;

            FastNoise noise = new FastNoise();
            noise.SetNoiseType(FastNoise.NoiseType.PerlinFractal);
            
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    float value = noise.GetNoise01(x, y);
                    pixels[y * width + x] = new Color(value, value, value);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            /*for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);

                    var value = noise.GetNoise01(x, y);
                    TilemapUtils.DebugTile(pos, new Color(value, value, value));
                }
            }*/
        }

        /*void OnDrawGizmosSelected()
        {
            FastNoise noise = new FastNoise();
            noise.SetNoiseType(FastNoise.NoiseType.PerlinFractal);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);

                    var value = noise.GetNoise01(x, y);

                    Gizmos.color = new Color(value, value, value);
                    Gizmos.DrawCube(Gamesystem.Instance.StructuresTilemap.CellToWorld(pos), new Vector3(1, 1, 1));
                    //TilemapUtils.DebugTile(pos, new Color(value, value, value));
                }
            }

            // Draw a semitransparent blue cube at the transforms position
            
        }*/

        /*void OnDrawGizmos()
        {
            Gizmos.color = new Color(1, 0, 0, 0.5f);
            Gizmos.DrawCube(transform.position, new Vector3(1, 1, 1));
        }*/


    }
}
