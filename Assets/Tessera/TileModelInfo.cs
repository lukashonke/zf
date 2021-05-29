using DeBroglie;
using DeBroglie.Topo;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Tessera
{
    /// <summary>
    /// Contains a basic summary of connecitivty information about a set of tiles.
    /// </summary>
    internal class TileModelInfo
    {
        public List<(Tile, float)> AllTiles { get; set; }

        public List<InternalAdjacency> InternalAdjacencies { get; set; }

        public Dictionary<CellFaceDir, List<(FaceDetails, Tile)>> TilesByDirection { get; set; }

        public BiMap<CellFaceDir, Direction> DirectionMapping { get; set; }

        internal class InternalAdjacency
        {
            public Tile Src { get; set; }
            public Tile Dest { get; set; }
            public CellFaceDir OffsetDir { get; set; }
            public CellFaceDir GridDir { get; set; }
        }


        /// <summary>
        /// Summarizes the tiles, in preparation for building a model.
        /// </summary>
        internal static TileModelInfo Create(List<TileEntry> tiles, ICellType cellType)
        {
            var allTiles = new List<(Tile, float)>();
            var internalAdjacencies = new List<InternalAdjacency>();

            var directionMapping = DeBroglieUtils.GetDirectionMapping(cellType);

            var tilesByDirection = cellType.GetFaceDirs().ToDictionary(d => d, _ => new List<(FaceDetails, Tile)>());

            var tileCosts = new Dictionary<TesseraTile, int>();

            if (tiles == null || tiles.Count == 0)
            {
                throw new Exception("Cannot run generator with zero tiles configured.");
            }

            // Generate all tiles, and extract their face details
            foreach (var tileEntry in tiles)
            {
                var tile = tileEntry.tile;

                if (tile == null)
                    continue;
                if (!IsContiguous(tile))
                {
                    Debug.LogWarning($"Cannot use {tile} as it is not contiguous");
                    continue;
                }

                foreach (var rot in cellType.GetRotations(tile.rotatable, tile.reflectable, tile.rotationGroupType))
                {
                    // Set up internal connections
                    foreach (var offset in tile.offsets)
                    {
                        var modelTile = new Tile(new ModelTile(tile, rot, offset));

                        allTiles.Add((modelTile, tileEntry.weight / tile.offsets.Count));

                        if (tile.offsets.Count > 1)
                        {
                            foreach (var faceDir in cellType.GetFaceDirs())
                            {
                                if (cellType.TryMove(offset, faceDir, out var offset2))
                                {
                                    if (tile.offsets.Contains(offset2))
                                    {
                                        var modelTile2 = new Tile(new ModelTile(tile, rot, offset2));
                                        internalAdjacencies.Add(new InternalAdjacency
                                        {
                                            Src = modelTile,
                                            Dest = modelTile2,
                                            OffsetDir = faceDir,
                                            GridDir = cellType.Rotate(faceDir, rot),
                                        });
                                    }
                                }
                            }
                        }
                    }

                    // Set up external connections
                    foreach (var (offset, faceDir, faceDetails) in tile.faceDetails)
                    {
                        var modelTile = new Tile(new ModelTile(tile, rot, offset));

                        var (rFaceDir, rFaceDetails) = cellType.RotateBy(faceDir, faceDetails, rot);
                        tilesByDirection[rFaceDir].Add((rFaceDetails, modelTile));
                    }
                }
            }

            return new TileModelInfo
            {
                AllTiles = allTiles,
                InternalAdjacencies = internalAdjacencies,
                TilesByDirection = tilesByDirection,
                DirectionMapping = directionMapping,
            };
        }

        private static bool IsContiguous(TesseraTileBase tile)
        {
            if (!(tile is TesseraTile))
            {
                // TODO
                return true;
            }

            if (tile.offsets.Count == 1)
                return true;

            // Floodfill offset
            var offsets = new HashSet<Vector3Int>(tile.offsets);
            var toRemove = new Stack<Vector3Int>();
            toRemove.Push(offsets.First());
            while (toRemove.Count > 0)
            {
                var o = toRemove.Pop();
                offsets.Remove(o);

                foreach (CubeFaceDir faceDir in Enum.GetValues(typeof(CubeFaceDir)))
                {
                    var o2 = o + faceDir.Forward();
                    if (offsets.Contains(o2))
                    {
                        toRemove.Push(o2);
                    }
                }
            }

            return offsets.Count == 0;
        }
    }
}
