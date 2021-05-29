using DeBroglie;
using DeBroglie.Constraints;
using DeBroglie.Topo;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Tessera.TesseraGeneratorHelper;

namespace Tessera
{
    /// <summary>
    /// Utilities applying ITesseraInitialConstraint
    /// </summary>
    internal class TesseraInitialConstraintHelper
    {
        private readonly TilePropagator propagator;
        private readonly IGrid grid;
        private readonly ICellType cellType;
        private readonly TileModelInfo tileModelInfo;
        private readonly TesseraPalette palette;
        private readonly HashSet<Tile> allTiles;

        // Use existing objects as initial constraint
        HashSet<(Vector3Int, CellFaceDir)> isConstrained = new HashSet<(Vector3Int, CellFaceDir)>();

        public TesseraInitialConstraintHelper(TilePropagator propagator,
            IGrid grid,
            TileModelInfo tileModelInfo,
            TesseraPalette palette)
        {
            this.propagator = propagator;
            this.grid = grid;
            this.cellType = grid.CellType;
            this.tileModelInfo = tileModelInfo;
            this.palette = palette;

            this.allTiles = new HashSet<Tile>(tileModelInfo.AllTiles.Select(x => x.Item1));
        }

        public void Apply(ITesseraInitialConstraint initialConstraint)
        {
            var topology = propagator.Topology;

            if (initialConstraint is TesseraInitialConstraint faceConstraint)
            {
                foreach (var (offset, faceDir, faceDetails) in faceConstraint.faceDetails)
                {
                    if (grid.TryMoveByOffset(faceConstraint.cell, offset, faceConstraint.rotation, out var dest))
                    {
                        var (rotatedFaceDir, rotatedFaceDetails) = cellType.RotateBy(faceDir, faceDetails, faceConstraint.rotation);
                        FaceConstrain(dest, rotatedFaceDir, rotatedFaceDetails);
                    }
                }
            }

            else if (initialConstraint is TesseraPinConstraint pin)
            {
                var offset = pin.tile.offsets.First();
                var modelTile = new ModelTile
                {
                    Tile = (TesseraTile)pin.tile,
                    Offset = offset,
                    Rotation = pin.rotation,
                };
                if(!allTiles.Contains(new Tile(modelTile)))
                {
                    throw new Exception($"Cannot do pin {pin.name} as the tile is not included in the generator");
                }
                if(!grid.TryMoveByOffset(pin.cell, offset, pin.rotation, out var dest))
                {
                    throw new Exception($"Cannot do pin {pin.name} as the tile location wasn't found.");
                }
                propagator.Select(dest.x, dest.y, dest.z, new Tile(modelTile));
            }
            else if (initialConstraint is TesseraVolumeFilter volumeFilter)
            {
                if (volumeFilter.volumeType == VolumeType.TilesetFilter)
                {
                    var tilesHs = new HashSet<TesseraTileBase>(volumeFilter.tiles);
                    var tileSet = propagator.CreateTileSet(tileModelInfo.AllTiles
                        .Select(x => x.Item1)
                        .Where(x => tilesHs.Contains(((ModelTile)x.Value).Tile)));
                    foreach (var cell in volumeFilter.cells)
                    {
                        propagator.Select(cell.x, cell.y, cell.z, tileSet);
                    }
                }
            }
            else
            {
                throw new Exception($"Unexpected initial constraint type {initialConstraint.GetType()}");
            }
        }

        // Deprecate this, it depends on p being *outside* of bounds
        void FaceConstrain(Vector3Int p, CellFaceDir faceDir, FaceDetails faceDetails)
        {
            var p1 = p;
            if (grid.TryMove(p1, faceDir, out var p2, out var faceDir2, out var _))
            {
                FaceConstrain2(p2, faceDir2, faceDetails);
            }
        }

        public void FaceConstrain2(Vector3Int p2, CellFaceDir inverseFaceDir, FaceDetails faceDetails)
        {
            var mask = propagator.Topology.Mask;
            if (grid.InBounds(p2) && (mask == null || mask[grid.GetIndex(p2)]) && isConstrained.Add((p2, inverseFaceDir)))
            {
                //Debug.Log(("face constraint", p2, inverseDir, faceDetails));

                var matchingTiles = tileModelInfo.TilesByDirection[inverseFaceDir]
                    .Where(x => palette.Match(faceDetails, x.Item1))
                    .Select(x => x.Item2)
                    .ToList();

                propagator.Select(p2.x, p2.y, p2.z, matchingTiles);
            }
        }


        // Alter the initial mask
        public static bool[] GetMask(IGrid grid, ITopology topology, IEnumerable<ITesseraInitialConstraint> initialConstraints)
        {
            var mask = topology.Mask ?? topology.GetIndices().Select(x => true).ToArray();

            var cellType = grid.CellType;

            // Use existing objects as mask
            foreach (var ic in initialConstraints)
            {
                if (ic is TesseraInitialConstraint faceConstraint)
                {
                    foreach (var offset in faceConstraint.offsets)
                    {
                        if (grid.TryMoveByOffset(faceConstraint.cell, offset, faceConstraint.rotation, out var p2))
                        {
                            if (grid.InBounds(p2))
                                mask[grid.GetIndex(p2)] = false;
                        }
                    }
                }
                else if (ic is TesseraPinConstraint pinConstraint)
                {
                }
                else if (ic is TesseraVolumeFilter volumeFilter)
                {
                    if(volumeFilter.volumeType == VolumeType.MaskOut)
                    {
                        foreach(var cell in volumeFilter.cells)
                        {
                            mask[grid.GetIndex(cell)] = false;
                        }
                    }
                }
                else
                {
                    throw new Exception($"Unexpected initial constraint type {ic.GetType()}");
                }
            }

            return mask;
        }
    }
}
