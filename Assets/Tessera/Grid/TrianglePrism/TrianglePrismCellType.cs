using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Tessera
{
    /// <summary>
    /// > [!Note]
    /// > This class is available only in Tessera Pro
    /// </summary>
    public class TrianglePrismCellType : ICellType
    {
        private static TrianglePrismCellType instance;

        public static TrianglePrismCellType Instance => instance ?? (instance = new TrianglePrismCellType());

        public IEnumerable<CellFaceDir> FindPath(Vector3Int startOffset, Vector3Int endOffset)
        {
            var offset = startOffset;
            var pointsUp = TrianglePrismGeometryUtils.PointsUp(offset);
            while (offset != endOffset)
            {
                if(offset.y > endOffset.y)
                {
                    offset.y -= 1;
                    yield return (CellFaceDir)TrianglePrismFaceDir.Down;
                    continue;
                }
                if (offset.y < endOffset.y)
                {
                    offset.y += 1;
                    yield return (CellFaceDir)TrianglePrismFaceDir.Up;
                    continue;
                }
                var dx = endOffset.x - offset.x;
                var dz = endOffset.z - offset.z;
                if (pointsUp)
                {
                    if (dz < 0)
                    {
                        offset += TrianglePrismFaceDir.Back.OffsetDelta();
                        yield return (CellFaceDir)TrianglePrismFaceDir.Back;
                    }
                    else if(dx + dz > 0)
                    {
                        offset += TrianglePrismFaceDir.ForwardRight.OffsetDelta();
                        yield return (CellFaceDir)TrianglePrismFaceDir.ForwardRight;
                    }
                    else
                    {
                        offset += TrianglePrismFaceDir.ForwardLeft.OffsetDelta();
                        yield return (CellFaceDir)TrianglePrismFaceDir.ForwardLeft;
                    }
                }
                else
                {
                    if (dz > 0)
                    {
                        offset += TrianglePrismFaceDir.Forward.OffsetDelta();
                        yield return (CellFaceDir)TrianglePrismFaceDir.Forward;
                    }
                    else if (dx + dz > 0)
                    {
                        offset += TrianglePrismFaceDir.BackRight.OffsetDelta();
                        yield return (CellFaceDir)TrianglePrismFaceDir.BackRight;
                    }
                    else
                    {
                        offset += TrianglePrismFaceDir.BackLeft.OffsetDelta();
                        yield return (CellFaceDir)TrianglePrismFaceDir.BackLeft;
                    }
                }
                pointsUp = !pointsUp;
                
            }
        }

        public Vector3 GetCellCenter(Vector3Int offset, Vector3 center, Vector3 tileSize)
        {
            return TrianglePrismGeometryUtils.GetCellCenter(offset, center, tileSize);
        }

        public IEnumerable<CellFaceDir> GetFaceDirs() => new[]
        {
            (CellFaceDir)TrianglePrismFaceDir.Forward,
            (CellFaceDir)TrianglePrismFaceDir.Back,
            (CellFaceDir)TrianglePrismFaceDir.Up,
            (CellFaceDir)TrianglePrismFaceDir.Down,
            (CellFaceDir)TrianglePrismFaceDir.ForwardRight,
            (CellFaceDir)TrianglePrismFaceDir.ForwardLeft,
            (CellFaceDir)TrianglePrismFaceDir.BackRight,
            (CellFaceDir)TrianglePrismFaceDir.BackLeft
        };

        public IEnumerable<(CellFaceDir, CellFaceDir)> GetFaceDirPairs() => new[]
        {
            ((CellFaceDir)TrianglePrismFaceDir.Forward, (CellFaceDir)TrianglePrismFaceDir.Back),
            ((CellFaceDir)TrianglePrismFaceDir.Up, (CellFaceDir)TrianglePrismFaceDir.Down),
            ((CellFaceDir)TrianglePrismFaceDir.ForwardRight, (CellFaceDir)TrianglePrismFaceDir.BackLeft),
            ((CellFaceDir)TrianglePrismFaceDir.ForwardLeft, (CellFaceDir)TrianglePrismFaceDir.BackRight),
        };

        public CellRotation GetIdentity()
        {
            return TriangleRotation.Identity;
        }

        public Matrix4x4 GetMatrix(CellRotation rotation)
        {
            var triRotation = (TriangleRotation)rotation;
            var m = triRotation.IsReflection ? Matrix4x4.Scale(new Vector3(-1, 1, 1)) : Matrix4x4.identity;
            m = Matrix4x4.Rotate(Quaternion.Euler(0, -60 * triRotation.Rotation, 0)) * m;
            return m;
        }

        private readonly static IDictionary<RotationGroupType, CellRotation[]> RotationsByGroupType = new Dictionary<RotationGroupType, CellRotation[]>()
        {
            {
                RotationGroupType.None,
                new[]
                {
                    (CellRotation)(TriangleRotation.Identity),
                    (CellRotation)(TriangleRotation.ReflectX),
                }
            },
            {
                RotationGroupType.XZ,
                TriangleRotation.All.Select(x => (CellRotation)x).ToArray()

            },
            {
                RotationGroupType.All,
                TriangleRotation.All.Select(x => (CellRotation)x).ToArray()
            },
        };

        public IList<CellRotation> GetRotations(bool rotatable = true, bool reflectable = true, RotationGroupType rotationGroupType = RotationGroupType.All)
        {
            if (rotatable)
            {
                var rotations = RotationsByGroupType[rotationGroupType];
                if (reflectable)
                {
                    return rotations;
                }
                else
                {
                    return new ArraySegment<CellRotation>(rotations, 0, rotations.Length / 2);
                }
            }
            else
            {

                if (reflectable)
                {
                    return new[]
                    {
                        (CellRotation)(TriangleRotation.Identity),
                        (CellRotation)(TriangleRotation.ReflectX),
                    };
                }
                else
                {

                    return new[]
                    {
                        (CellRotation)(TriangleRotation.Identity),
                    };
                }
            }
        }

        public CellFaceDir Invert(CellFaceDir faceDir)
        {
            switch ((TrianglePrismFaceDir)faceDir)
            {
                case TrianglePrismFaceDir.Forward: return (CellFaceDir)TrianglePrismFaceDir.Back;
                case TrianglePrismFaceDir.Back: return (CellFaceDir)TrianglePrismFaceDir.Forward;
                case TrianglePrismFaceDir.Up: return (CellFaceDir)TrianglePrismFaceDir.Down;
                case TrianglePrismFaceDir.Down: return (CellFaceDir)TrianglePrismFaceDir.Up;
                case TrianglePrismFaceDir.ForwardRight: return (CellFaceDir)TrianglePrismFaceDir.BackLeft;
                case TrianglePrismFaceDir.ForwardLeft: return (CellFaceDir)TrianglePrismFaceDir.BackRight;
                case TrianglePrismFaceDir.BackRight: return (CellFaceDir)TrianglePrismFaceDir.ForwardLeft;
                case TrianglePrismFaceDir.BackLeft: return (CellFaceDir)TrianglePrismFaceDir.ForwardRight;
                default: throw new Exception();
            }
        }

        public CellRotation Invert(CellRotation a)
        {
            return ((TriangleRotation)a).Invert();
        }

        public CellRotation Multiply(CellRotation a, CellRotation b)
        {
            return (a * (TriangleRotation)b);
        }

        public CellFaceDir Rotate(CellFaceDir faceDir, CellRotation rotation)
        {
            return (CellFaceDir)(((TriangleRotation)rotation) * ((TrianglePrismFaceDir)faceDir));
        }

        public (CellFaceDir, FaceDetails) RotateBy(CellFaceDir faceDir, FaceDetails faceDetails, CellRotation rotation)
        {
            var trianglePrismFaceDir = (TrianglePrismFaceDir)faceDir;
            var triangleRotation = (TriangleRotation)rotation;
            if (trianglePrismFaceDir.IsUpDown())
            {
                var newFaceDetails = faceDetails.Clone();
                if (triangleRotation.IsReflection)
                    newFaceDetails.TriangleReflectX();
                for (var i = 0; i < triangleRotation.Rotation; i+= 2)
                    newFaceDetails.TriangleRotateCw();
                return (faceDir, newFaceDetails);
            }
            else
            {
                var newSide = triangleRotation * trianglePrismFaceDir.GetSide();
                var newFaceDetails = faceDetails.Clone();
                if (triangleRotation.IsReflection)
                    newFaceDetails.ReflectX();
                return ((CellFaceDir)TrianglePrismGeometryUtils.FromSide(newSide), newFaceDetails);
            }
        }

        public bool TryMove(Vector3Int offset, CellFaceDir dir, out Vector3Int dest)
        {
            dest = offset + ((TrianglePrismFaceDir)dir).OffsetDelta();
            return ((TrianglePrismFaceDir)dir).IsValid(offset);
        }
    }
}
