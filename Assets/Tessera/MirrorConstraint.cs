using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeBroglie;
using DeBroglie.Constraints;
using DeBroglie.Models;
using DeBroglie.Rot;
using DeBroglie.Topo;
using DeBroglie.Trackers;
using UnityEngine;

namespace Tessera
{
    /// <summary>
    /// Ensures that the generation is symmetric when x-axis mirrored.
    /// If there are any tile constraints, they will not be mirrored.
    /// > [!Note]
    /// > This class is available only in Tessera Pro
    /// </summary>
    [AddComponentMenu("Tessera/Mirror Constraint", 20)]
    [RequireComponent(typeof(TesseraGenerator))]
    public class MirrorConstraint : TesseraConstraint
    {
        /// <summary>
        /// If set, <see cref="symmetricTilesX"/> and <see cref="symmetricTilesZ"/> is used to determine symmetric tiles.
        /// Otherwise, they are automatically detected.
        /// </summary>
        public bool hasSymmetricTiles;

        /// <summary>
        /// If <see cref="hasSymmetricTiles"/>, this set specifies tiles that look the same before and after x-reflection.
        /// If <see cref="hasSymmetricTiles"/> is not set, this list is automatically inferred by inspecting the tile's paint.
        /// </summary>
        public List<TesseraTileBase> symmetricTilesX = new List<TesseraTileBase>();

        /// <summary>
        /// If <see cref="hasSymmetricTiles"/>, this set specifies tiles that look the same before and after y-reflection.
        /// If <see cref="hasSymmetricTiles"/> is not set, this list is automatically inferred by inspecting the tile's paint.
        /// </summary>
        public List<TesseraTileBase> symmetricTilesY = new List<TesseraTileBase>();

        /// <summary>
        /// If <see cref="hasSymmetricTiles"/>, this set specifies tiles that look the same before and after z-reflection.
        /// If <see cref="hasSymmetricTiles"/> is not set, this list is automatically inferred by inspecting the tile's paint.
        /// </summary>
        public List<TesseraTileBase> symmetricTilesZ = new List<TesseraTileBase>();

        public Axis axis;

        public enum Axis
        {
            X,
            Y,
            Z,
            W,
        }


        private IEnumerable<TesseraTileBase> GetSymmetricTilesX()
        {
            var generator = GetComponent<TesseraGenerator>();
            var cellType = generator.CellType;
            var mirrorOps = MirrorUtils.GetMirrorOps(cellType);

            var f = MirrorUtils.IsSymmetricFunc(cellType, mirrorOps, (CellFaceDir)CubeFaceDir.Right);
            return generator.tiles.Select(x => x.tile).Where(f).ToList();
        }

        private IEnumerable<TesseraTileBase> GetSymmetricTilesY()
        {
            var generator = GetComponent<TesseraGenerator>();
            var cellType = generator.CellType;
            var mirrorOps = MirrorUtils.GetMirrorOps(cellType);

            var f = MirrorUtils.IsSymmetricFunc(cellType, mirrorOps, (CellFaceDir)CubeFaceDir.Up);
            return generator.tiles.Select(x => x.tile).Where(f).ToList();
        }

        private IEnumerable<TesseraTileBase> GetSymmetricTilesZ()
        {
            var generator = GetComponent<TesseraGenerator>();
            var cellType = generator.CellType;
            var mirrorOps = MirrorUtils.GetMirrorOps(cellType);

            var f = MirrorUtils.IsSymmetricFunc(cellType, mirrorOps, (CellFaceDir)CubeFaceDir.Forward);
            return generator.tiles.Select(x => x.tile).Where(f).ToList();
        }

        public void SetSymmetricTiles()
        {
            symmetricTilesX = GetSymmetricTilesX().ToList();
            symmetricTilesY = GetSymmetricTilesY().ToList();
            symmetricTilesZ = GetSymmetricTilesZ().ToList();
        }

        internal override IEnumerable<ITileConstraint> GetTileConstraint(TileModelInfo tileModelInfo, IGrid grid)
        {
            var generator = GetComponent<TesseraGenerator>();
            if (generator.surfaceMesh != null)
            {
                throw new Exception("Mirror constraint not supported on surface meshes");
            }

            var cellType = generator.CellType;
            var mirrorOps = MirrorUtils.GetMirrorOps(cellType);
            var modelTiles = new HashSet<ModelTile>(tileModelInfo.AllTiles.Select(x => (ModelTile)x.Item1.Value));

            if (cellType is CubeCellType)
            {
                var axisDir = axis == Axis.X ? CubeFaceDir.Right : axis == Axis.Y ? CubeFaceDir.Up : CubeFaceDir.Forward;

                var symmetricTilesX = new HashSet<TesseraTileBase>(hasSymmetricTiles ? this.symmetricTilesX : GetSymmetricTilesX());
                var symmetricTilesY = new HashSet<TesseraTileBase>(hasSymmetricTiles ? this.symmetricTilesY : GetSymmetricTilesY());
                var symmetricTilesZ = new HashSet<TesseraTileBase>(hasSymmetricTiles ? this.symmetricTilesZ : GetSymmetricTilesZ());


                yield return new InnerMirrorConstraint
                {
                    mirrorOps = mirrorOps,
                    axis = (CellFaceDir)axisDir,
                    cellType = cellType,
                    modelTiles = modelTiles,
                    symmetricByAxis = new Dictionary<CellFaceDir, HashSet<TesseraTileBase>>() {
                        { (CellFaceDir)CubeFaceDir.Left, symmetricTilesX },
                        { (CellFaceDir)CubeFaceDir.Right, symmetricTilesX },
                        { (CellFaceDir)CubeFaceDir.Up, symmetricTilesY },
                        { (CellFaceDir)CubeFaceDir.Down, symmetricTilesY },
                        { (CellFaceDir)CubeFaceDir.Forward, symmetricTilesZ },
                        { (CellFaceDir)CubeFaceDir.Back, symmetricTilesZ },
                },
                };

            }
            else if (cellType is HexPrismCellType)
            {
                var axisDir = axis == Axis.X ? HexPrismFaceDir.Right : axis == Axis.Y ? HexPrismFaceDir.Up : axis == Axis.Z ? HexPrismFaceDir.ForwardLeft : HexPrismFaceDir.ForwardRight;

                yield return new InnerMirrorConstraint
                {
                    grid = grid,
                    mirrorOps = mirrorOps,
                    axis = (CellFaceDir)axisDir,
                    cellType = cellType,
                    modelTiles = modelTiles,
                    symmetricByAxis = cellType.GetFaceDirPairs()
                        .Where(t => mirrorOps.CanReflect(t.Item1))
                        .SelectMany(t =>
                        {
                            var f = MirrorUtils.IsSymmetricFunc(cellType, mirrorOps, t.Item1);
                            var symmetricTiles = new HashSet<TesseraTileBase>(generator.tiles.Select(x => x.tile).Where(f));
                            return new[]
                        {
                        (t.Item1, symmetricTiles),
                        (t.Item2, symmetricTiles),
                        };
                        }).ToDictionary(x => x.Item1, x => x.Item2),
                };
            }
            else if (cellType is TrianglePrismCellType)
            {
                // TODO
                var axisDir = TrianglePrismFaceDir.Up;
                yield return new InnerMirrorConstraint
                {
                    grid = grid,
                    mirrorOps = mirrorOps,
                    axis = (CellFaceDir)axisDir,
                    cellType = cellType,
                    modelTiles = modelTiles,
                    symmetricByAxis = cellType.GetFaceDirPairs()
                        .Where(t => mirrorOps.CanReflect(t.Item1))
                        .SelectMany(t =>
                        {
                            var f = MirrorUtils.IsSymmetricFunc(cellType, mirrorOps, t.Item1);
                            var symmetricTiles = new HashSet<TesseraTileBase>(generator.tiles.Select(x => x.tile).Where(f));
                            return new[]
                        {
                        (t.Item1, symmetricTiles),
                        (t.Item2, symmetricTiles),
                        };
                        }).ToDictionary(x => x.Item1, x => x.Item2),
                };
            }
            else
            {
                throw new Exception();
            }
        }

        private class InnerMirrorConstraint : SymmetryConstraint
        {
            public IGrid grid;
            public MirrorUtils.IMirrorOps mirrorOps;
            public CellFaceDir axis;
            public ICellType cellType;
            public IDictionary<CellFaceDir, HashSet<TesseraTileBase>> symmetricByAxis;
            public HashSet<ModelTile> modelTiles;

            protected override bool TryMapIndex(TilePropagator propagator, int i, out int i2)
            {
                return mirrorOps.ReflectIndex(axis, grid, propagator.Topology, i, out i2);
            }

            protected override bool TryMapTile(Tile tile, out Tile tile2)
            {
                var modelTile = (ModelTile)tile.Value;

                var rotatedAxis = cellType.Rotate(axis, cellType.Invert(modelTile.Rotation));
                var symmetricTiles = symmetricByAxis[rotatedAxis];
                if(symmetricTiles.Contains(modelTile.Tile))
                {
                    tile2 = tile;
                    return true;
                }
                var newRotation = cellType.Multiply(mirrorOps.GetRotation(axis), modelTile.Rotation);
                var modelTile2 = new ModelTile
                {
                    Tile = modelTile.Tile,
                    Rotation = newRotation,
                    Offset = modelTile.Offset,
                };
                if(modelTiles.Contains(modelTile2))
                {
                    tile2 = new Tile(modelTile2);
                    return true;
                }
                else
                {
                    tile2 = default;
                    return false;
                }
            }
        }
    }
}
