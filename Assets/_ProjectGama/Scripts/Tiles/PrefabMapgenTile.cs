using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Tiles
{
    [CreateAssetMenu(fileName = "PrefabMapGenTile", menuName = "Gama/PrefabMapGenTile")]
    public class PrefabMapgenTile : Tile
    {
        public GameObject prefab;
        
        public void OnEnable()
        {
            if (prefab != null)
            {
                var sr = prefab.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    this.sprite = sr.sprite;
                }
            }
        }
    }
}