using DeBroglie;
using DeBroglie.Constraints;
using DeBroglie.Models;
using DeBroglie.Rot;
using DeBroglie.Topo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Profiling;

namespace Tessera
{
    [Serializable]
    public class TileList
    {
        public List<TesseraTileBase> tiles;
    }


    /// <summary>
    /// GameObjects with this behaviour contain utilities to generate tile based levels using Wave Function Collapse (WFC).
    /// Call <see cref="Generate"/> or <see cref="StartGenerate"/> to run.
    /// The generation takes the following steps:
    /// * Inspect the tiles in <see cref="tiles"/> and work out how they rotate and connect to each other.
    /// * Setup any initial constraints that fix parts of the generation (<see cref="TesseraGenerateOptions.initialConstraints"/>).
    /// * Fix the boundary of the generation if <see cref="skyBox"/> is set.
    /// * Generate a set of tile instances that fits the above tiles and constraints.
    /// * Optionally <see cref="retries"/> or <see cref="backtrack"/>.
    /// * Instantiates the tile instances.
    /// </summary>
    [AddComponentMenu("Tessera/Tessera Generator")]
    public class TesseraGenerator : MonoBehaviour
    {


        [SerializeField]
        [Tooltip("The size of the generator area, counting in cells.")]
        private Vector3Int m_size = new Vector3Int(10, 1, 10);


        /// <summary>
        /// The size of the generator area, counting in cells each of size <see cref="tileSize"/>.
        /// </summary>
        public Vector3Int size
        {
            get { return m_size; }
            set
            {
                m_size = value;
            }
        }

        [SerializeField]
        [Tooltip("The local position of the center of the area to generate.")]
        private Vector3 m_center = Vector3.zero;

        /// <summary>
        /// The local position of the center of the area to generate.
        /// </summary>
        public Vector3 center
        {
            get
            {
                return m_center;
            }
            set
            {
                m_center = value;
            }
        }

        public Vector3 origin
        {
            get
            {
                var cellType = CellType;
                if (cellType == HexPrismCellType.Instance)
                {
                    return center - HexGeometryUtils.GetCellCenter(size - Vector3Int.one, Vector3.zero, tileSize) / 2;
                }
                else if (cellType == TrianglePrismCellType.Instance)
                {
                    var o = center - TrianglePrismGeometryUtils.GetCellCenter(size - Vector3Int.one, Vector3.zero, tileSize) / 2;
                    if((size.x & 1) == 1)
                    {
                        o.z += -TrianglePrismGeometryUtils.GetCellCenter(new Vector3Int(1, 0, 0), Vector3.zero, tileSize).z / 2;
                    }
                    return o;
                }
                else
                {
                    return center - CubeGeometryUtils.GetCellCenter(size - Vector3Int.one, Vector3.zero, tileSize) / 2;
                }
            }
            set
            {
                var cellType = CellType;
                if (cellType == HexPrismCellType.Instance)
                {
                    center = value + HexGeometryUtils.GetCellCenter(size - Vector3Int.one, Vector3.zero, tileSize) / 2;
                }
                else if (cellType == TrianglePrismCellType.Instance)
                {
                    center = value + TrianglePrismGeometryUtils.GetCellCenter(size - Vector3Int.one, Vector3.zero, tileSize) / 2;
                    if ((size.x & 1) == 1)
                    {
                        m_center.z += TrianglePrismGeometryUtils.GetCellCenter(new Vector3Int(1, 0, 0), Vector3.zero, tileSize).z / 2;
                    }
                }
                else
                {
                    center = value + CubeGeometryUtils.GetCellCenter(size - Vector3Int.one, Vector3.zero, tileSize) / 2;
                }
            }
        }

        /// <summary>
        /// The area of generation.
        /// Setting this will cause the size to be rounded to a multiple of <see cref="tileSize"/>
        /// </summary>
        public Bounds bounds
        {
            get
            {
                return new Bounds(m_center, Vector3.Scale(tileSize, m_size));
            }
            set
            {
                m_center = value.center;
                m_size = new Vector3Int(
                    Math.Max(1, (int)Math.Round(value.size.x / tileSize.x)),
                    Math.Max(1, (int)Math.Round(value.size.y / tileSize.y)),
                    Math.Max(1, (int)Math.Round(value.size.z / tileSize.z))
                    );
            }
        }

        /// <summary>
        /// The list of tiles eligable for generation.
        /// </summary>
        [Tooltip("The list of tiles eligable for generation.")]
        public List<TileEntry> tiles = new List<TileEntry>();

        /// <summary>
        /// The stride between each cell in the generation.
        /// "big" tiles may occupy a multiple of this tile size.
        /// </summary>
        [Tooltip("The stride between each cell in the generation.")]
        public Vector3 tileSize = Vector3.one;

        /// <summary>
        /// If set, backtracking will be used during generation.
        /// Backtracking can find solutions that would otherwise be failures,
        /// but can take a long time.
        /// </summary>
        [Tooltip("If set, backtracking will be used during generation.\nBacktracking can find solutions that would otherwise be failures, but can take a long time.")]
        public bool backtrack = false;

        /// <summary>
        /// If backtracking is off, how many times to retry generation if a solution
        /// cannot be found.
        /// </summary>
        [Tooltip("How many times to retry generation if a solution cannot be found.")]
        public int retries = 5;

        /// <summary>
        /// How many steps to take before retrying from the start.
        /// </summary>
        [Tooltip("How many steps to take before retrying from the start.")]
        public int stepLimit = 0;

        /// <summary>
        /// Controls the algorithm used internally for Wave Function Collapse.
        /// </summary>
        [Tooltip("Controls the algorithm used internally for Wave Function Collapse.")]
        public TesseraWfcAlgorithm algorithm;

        /// <summary>
        /// Records undo/redo when run by pressing the Generate button in the Inspector.
        /// </summary>
        [Tooltip("Records undo/redo when run in the editor.")]
        public bool recordUndo = true;

        /// <summary>
        /// If set, this tile is used to define extra initial constraints for the boundary.
        /// </summary>
        [Tooltip("If set, this tile is used to define extra initial constraints for the boundary.")]
        public TesseraTileBase skyBox = null;

        /// <summary>
        /// If true, then active tiles in the scene will be taken as initial constraints.
        /// If false, then no initial constraints are used.
        /// Using <see cref="TesseraGenerateOptions.initialConstraints"/> overrides either outcome.
        /// </summary>
        public bool searchInitialConstraints = true;

        /// <summary>
        /// Inherited from the first tile in <see cref="tiles"/>.
        /// </summary>
        public TesseraPalette palette => tiles.FirstOrDefault()?.tile?.palette ?? TesseraPalette.defaultPalette;

        /// <summary>
        /// If set, then tiles are generated on the surface of this mesh instead of a regular grid.
        /// </summary>
        [Tooltip("If set, then tiles are generated on the surface of this mesh instead of a regular grid.")]
        public Mesh surfaceMesh;

        /// <summary>
        /// Height above the surface mesh that the bottom layer of tiles is generated at.
        /// </summary>
        [Tooltip("Height above the surface mesh that the bottom layer of tiles is generated at.")]
        public float surfaceOffset;

        /// <summary>
        /// Controls how normals are treated for meshes deformed to fit the surfaceMesh.
        /// </summary>
        [Tooltip("Controls how normals are treated for meshes deformed to fit the surfaceMesh.")]
        public bool surfaceSmoothNormals;

        /// <summary>
        /// If true, and a <see cref="surfaceMesh"/> is set with multiple submeshes (materials),
        /// then use surfaceSubmeshTiles.
        /// </summary>
        [Tooltip("If true, filters which tiles appear on each material (submesh) of the surface mesh.")]
        public bool filterSurfaceSubmeshTiles;

        /// <summary>
        /// A list of tiles to filter each submesh of <see cref="surfaceMesh"/> to.
        /// Ignored unless <see cref="filterSurfaceSubmeshTiles"/> is true.
        /// </summary>
        public List<TileList> surfaceSubmeshTiles = new List<TileList>();


        /// <summary>
        /// Clear's previously generated content.
        /// </summary>
        public void Clear()
        {
            var output = GetComponent<ITesseraTileOutput>() ?? new InstantiateOutput(transform);
            output.ClearTiles();
        }

        /// <summary>
        /// Synchronously runs the generation process described in the class docs.
        /// </summary>
        /// <param name="onCreate">Called for each newly generated tile. By default, they are Instantiated in the scene.</param>
        public TesseraCompletion Generate(TesseraGenerateOptions options = null)
        {
            var e = StartGenerate(options);
            while (e.MoveNext()) { }
            return e.Result;
        }

        /// <summary>
        /// Runs Clear, then Generate
        /// </summary>
        public TesseraCompletion Regenerate(TesseraGenerateOptions options = null)
        {
            Clear();
            return Generate(options);
        }

        // Avoid using this, it is expensive. It's mostly here so that I can continue offering a compatible API.
        private IGrid GetGrid()
        {
            var cellType = CellType;
            if (surfaceMesh != null)
            {
                var surfaceMeshData = new MeshData(surfaceMesh);
                var moves = MeshGridBuilder.Build(surfaceMeshData, size.y);

                // Build the extended topology
                if (cellType is CubeCellType)
                {
                    return new QuadMeshGrid(cellType, surfaceMeshData, size.y, tileSize.y, surfaceOffset, surfaceSmoothNormals, moves);
                }
                else if (cellType is TrianglePrismCellType)
                {
                    return new TriangleMeshGrid(cellType, surfaceMeshData, size.y, tileSize.y, surfaceOffset, surfaceSmoothNormals, moves);
                }
                else
                {
                    throw new Exception();
                }
            }
            else if (cellType == HexPrismCellType.Instance)
            {
                return new HexPrismGrid(origin, size, tileSize);
            }
            else if (cellType == TrianglePrismCellType.Instance)
            {
                return new TrianglePrismGrid(origin, size, tileSize);
            }
            else
            {
                return new CubeGrid(origin, size, tileSize);
            }
        }

        internal TesseraGeneratorHelper CreateTesseraGeneratorHelper(TesseraGenerateOptions options = null)
        {
            options = options ?? new TesseraGenerateOptions();
            var progress = options.progress;

            var seed = options.seed == 0 ? UnityEngine.Random.Range(int.MinValue, int.MaxValue) : options.seed;

            var xororng = new XoRoRNG(seed);

            Validate();

            var actualInitialConstraints = new List<ITesseraInitialConstraint>();

            var cellType = CellType;

            var tileModelInfo = TileModelInfo.Create(tiles, cellType);

            var grid = GetGrid();

            // TODO: Move this somewhere more appropriate
            if (surfaceMesh != null && filterSurfaceSubmeshTiles)
            {
                foreach (var (subMesh, tileList) in surfaceSubmeshTiles.Select((x, i) => (i, x)))
                {
                    var cells = grid.GetCells().Where(x => x.z == subMesh).ToList();
                    var volumeFilter = new TesseraVolumeFilter
                    {
                        name = "Submesh " + subMesh.ToString(),
                        tiles = tileList.tiles,
                        cells = cells,
                    };

                    actualInitialConstraints?.Add(volumeFilter);
                }
            }


            var initialConstraintBuilder = new TesseraInitialConstraintBuilder(transform, grid);
            var initialConstraints = options.initialConstraints ??
                (searchInitialConstraints ? (IEnumerable<ITesseraInitialConstraint>)initialConstraintBuilder.SearchInitialConstraints() : null);

            actualInitialConstraints.AddRange(initialConstraints);

            var constraints = GetTileConstraints(tileModelInfo, grid);

            var actualSkyBox = skyBox == null ? null : new TesseraInitialConstraint
            {
                faceDetails = skyBox.faceDetails,
                offsets = skyBox.offsets,
            };

            var helperOptions = new TesseraGeneratorHelperOptions
            {
                grid = grid,
                palette = palette,
                tileModelInfo = tileModelInfo,
                initialConstraints = actualInitialConstraints,
                constraints = constraints,
                skyBox = actualSkyBox,
                backtrack = backtrack,
                stepLimit = stepLimit,
                algorithm = algorithm,
                progress = progress,
                progressTiles = null,
                xororng = xororng,
                cancellationToken = options.cancellationToken,
            };

            return new TesseraGeneratorHelper(helperOptions);
        }

        /// <summary>
        /// Asynchronously runs the generation process described in the class docs, for use with StartCoroutine.
        /// </summary>
        /// <remarks>The default instantiation is still synchronous, so this can still cause frame glitches unless you override onCreate.</remarks>
        public EnumeratorWithResult<TesseraCompletion> StartGenerate(TesseraGenerateOptions options = null)
        {
            return new EnumeratorWithResult<TesseraCompletion>(StartGenerateInner(options));
        }
        
        private IEnumerator StartGenerateInner(TesseraGenerateOptions options = null)
        {
            options = options ?? new TesseraGenerateOptions();

            var generatorHelper = CreateTesseraGeneratorHelper(options);


            for (var r = 0; r < retries; r++)
            {
                var name = gameObject.name;
                TilePropagator propagator;
                TilePropagator Run()
                {
                    try
                    {
                        Profiler.BeginThreadProfiling("Tessera Generation", name);
                        generatorHelper.FullRun();
                        return generatorHelper.Propagator;
                    }
                    finally
                    {
                        Profiler.EndThreadProfiling();
                    }
                }

                if (options.multithreaded && Application.platform != RuntimePlatform.WebGLPlayer)
                {
                    var runTask = Task.Run(Run,  options.cancellationToken);

                    while (!runTask.IsCompleted)
                        yield return null;

                    options.cancellationToken.ThrowIfCancellationRequested();

                    propagator = runTask.Result;
                }
                else
                {
                    propagator = Run();
                }

                var status = propagator.Status;

                var contradictionTile = new ModelTile {};

                var result = propagator.ToValueArray<ModelTile?>(contradiction: contradictionTile);


                if (status == DeBroglie.Resolution.Contradiction)
                {
                    if (r < retries - 1)
                    {
                        continue;
                    }
                }


                var completion = new TesseraCompletion();
                completion.retries = r;
                completion.backtrackCount = propagator.BacktrackCount;
                completion.success = status == DeBroglie.Resolution.Decided;
                completion.tileInstances = GetTesseraTileInstances(result, generatorHelper.Grid).ToList();
                completion.contradictionLocation = completion.success ? null : DeBroglieUtils.GetContradictionLocation(result, generatorHelper.Grid);
                completion.isIncremental = false;
                completion.grid = generatorHelper.Grid;


                if (options.onComplete != null)
                {
                    options.onComplete(completion);
                }
                else
                {
                    HandleComplete(options, completion);
                }

                yield return completion;

                // Exit retries
                break;
            }
        }

        /// <summary>
        /// For validation purposes
        /// </summary>
        public IEnumerable<TesseraTileBase> GetMissizedTiles()
        {
            bool IsMissized(TesseraTileBase tile)
            {
                if (surfaceMesh != null) return false;
                var ignoreZ = tile.CellType is HexPrismCellType;
                if (size.x != 1 && tile.tileSize.x != tileSize.x) return true;
                if (size.y != 1 && tile.tileSize.y != tileSize.y) return true;
                if (size.z != 1 && tile.tileSize.z != tileSize.z && !ignoreZ) return true;

                return false;
            }

            return tiles.Select(x => x.tile)
                .Where(x => x != null)
                .Where(x => IsMissized(x));
        }


        /// <summary>
        /// For validation purposes
        /// </summary>
        public IList<ICellType> GetCellTypes()
        {
            return tiles.Select(x => x.tile)
                .Where(x => x != null)
                .Select(x => x.CellType)
                .Distinct()
                .ToList();
        }


        /// <summary>
        /// Checks tiles are consistently setup
        /// </summary>
        internal void Validate()
        {
            var allTiles = tiles.Select(x => x.tile).Where(x => x != null);
            if (surfaceMesh != null)
            {
                if (surfaceMesh.GetTopology(0) != MeshTopology.Quads && CellType is CubeCellType)
                {
                    Debug.LogWarning($"Mesh topology {surfaceMesh.GetTopology(0)} not supported with cubes. You need to select \"Keep Quads\" in the import options.");
                }
                if (surfaceMesh.GetTopology(0) != MeshTopology.Triangles && CellType is TrianglePrismCellType)
                {
                    Debug.LogWarning($"Mesh topology {surfaceMesh.GetTopology(0)} not supported with triangles. You need to deselect \"Keep Quads\" in the import options.");
                }
                if (!surfaceMesh.isReadable)
                {
                    Debug.LogWarning($"Surface mesh needs to be readable.");
                }
                //if (surfaceSmoothNormals && !surfaceMesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Tangent))
                if (surfaceSmoothNormals && surfaceMesh.tangents.Length == 0)
                {
                    Debug.LogWarning($"Surface mesh needs tangents to calculate smoothed normals. You need to select \"Calculate\" the tangent field of the import options.");
                }
                var unreadable = allTiles.Where(tile => tile.GetComponentsInChildren<MeshFilter>().Any(mf => !mf.sharedMesh.isReadable)).ToList();
                if (unreadable.Count > 0)
                {
                    Debug.LogWarning($"Some tiles have meshes that are not readable. They will not be transformed to fit the mesh. E.g {unreadable.First().name}");
                }
                if(filterSurfaceSubmeshTiles)
                {
                    for(var i=0;i< surfaceSubmeshTiles.Count;i++)
                    {
                        if(surfaceSubmeshTiles[i].tiles.Count == 0)
                        {
                            Debug.LogWarning($"Submesh {i} is filtered to zero tiles. Generation is impossible");
                        }
                    }
                }

                return;
            }

            if (Application.isPlaying && GetComponent<ITesseraTileOutput>() is TesseraMeshOutput)
            {
                var unreadable = allTiles.Where(tile => tile.GetComponentsInChildren<MeshFilter>().Any(mf => !mf.sharedMesh.isReadable)).ToList();
                if (unreadable.Count > 0)
                {
                    Debug.LogWarning($"Some tiles have meshes that are not readable. They will not be added to the mesh output. E.g {unreadable.First().name}");
                }
            }
            var cellTypes = GetCellTypes();
            if (cellTypes.Count > 1)
            {
                Debug.LogWarning($"You cannot mix tiles of multiple cell types, such as {string.Join(", ", cellTypes.Select(x => x.GetType().Name))} .\n");
            }

            var missizedTiles = GetMissizedTiles().ToList();
            if (missizedTiles.Count > 0)
            {
                Debug.LogWarning($"Some tiles do not have the same tileSize as the generator, {tileSize}, this can cause unexpected behaviour.\n" +
                    "NB: Big tiles should still share the same value of tileSize\n" +
                    "Affected tiles:\n" +
                    string.Join("\n", missizedTiles)
                    );
            }
        }

        /// <summary>
        /// Converts generator constraints into a format suitable for DeBroglie.
        /// </summary>
        private List<ITileConstraint> GetTileConstraints(TileModelInfo tileModelInfo, IGrid grid)
        {
            var l = new List<ITileConstraint>();
            foreach (var constraintComponent in GetComponents<TesseraConstraint>())
            {
                if (constraintComponent.enabled)
                {
                    var constraints = constraintComponent.GetTileConstraint(tileModelInfo, grid);
                    l.AddRange(constraints);
                }
            }
            return l;
        }

        /// <summary>
        /// Converts from DeBroglie's array format back to Tessera's.
        /// </summary>
        internal IEnumerable<TesseraTileInstance> GetTesseraTileInstances(ITopoArray<ModelTile?> result, IGrid grid)
        {
            var topology = result.Topology;
            var mask = topology.Mask ?? Enumerable.Range(0, topology.IndexCount).Select(x => true).ToArray();

            var empty = mask.ToArray();
            for (var x = 0; x < topology.Width; x++)
            {
                for (var y = 0; y < topology.Height; y++)
                {
                    for (var z = 0; z < topology.Depth; z++)
                    {
                        var p = new Vector3Int(x, y, z);
                        // Skip if already filled
                        if (!empty[grid.GetIndex(p)])
                            continue;
                        var modelTile = result.Get(x, y, z);
                        if (modelTile == null)
                            continue;
                        var rot = modelTile.Value.Rotation;
                        var tile = modelTile.Value.Tile;
                        if (tile == null)
                            continue;

                        var ti = GetTesseraTileInstance(x, y, z, modelTile.Value, grid);

                        // Fill locations
                        foreach (var p2 in ti.Cells)
                        {
                            if (grid.InBounds(p2))
                                empty[grid.GetIndex(p2)] = false;
                        }

                        if (ti != null)
                        {
                            yield return ti;
                        }
                    }
                }
            }
        }

        // TODO: Lift this to interface
        private bool TryWalkOffset(Vector3Int initialCell, Vector3Int initialOffset, Vector3Int finalOffset, CellRotation rotation, IGrid grid, out Vector3Int finalCell, out CellRotation finalCellRotation)
        {
            var cellType = grid.CellType;
            if (surfaceMesh == null)
            {
                if (cellType is CubeCellType)
                {
                    var cubeRotation = (CubeRotation)rotation;
                    finalCell = initialCell + cubeRotation * (finalOffset - initialOffset);
                    finalCellRotation = cubeRotation;
                    return true;
                }
            }
            // Shortcut
            if (initialOffset == finalOffset)
            {
                finalCell = initialCell;
                finalCellRotation = rotation;
                return true;
            }

            var cell = initialCell;
            foreach(var stepDir in cellType.FindPath(initialOffset, finalOffset))
            {
                var dir = cellType.Rotate(stepDir, rotation);
                if(!grid.TryMove(cell, dir, out cell, out var _, out var edgeRotation))
                {
                    finalCell = default;
                    finalCellRotation = default;
                    return false;
                }
                rotation = CellType.Multiply(edgeRotation, rotation);
            }
            finalCell = cell;
            finalCellRotation = rotation;
            return true;
        }

        internal TesseraTileInstance GetTesseraTileInstance(int x, int y, int z, ModelTile modelTile, IGrid grid)
        {
            var rot = modelTile.Rotation;
            var tile = modelTile.Tile;
            var cellType = grid.CellType;
            
            var p = new Vector3Int(x, y, z);

            var tileTrs = new TRS(cellType.GetMatrix(rot));

            var localTrs = grid.GetTRS(p) * tileTrs * new TRS(-cellType.GetCellCenter(modelTile.Offset, tile.center, tileSize));
            var worldTrs = TRS.World(transform) * localTrs;

            var newParent = gameObject.transform;

            (Vector3Int, CellRotation)[] cellsAndRotations
                 = tile.offsets.Select(offset =>
                {
                    if(!TryWalkOffset(p, modelTile.Offset, offset, rot, grid, out var cell, out var rotation))
                    {
                        throw new Exception($"BigTile {modelTile.Tile} is not fully contained in topology. This indicates an internal error.");
                    }
                    return (cell, rotation);
                }).ToArray();
            var instance = new TesseraTileInstance
            {
                Tile = tile,
                Position = worldTrs.Position,
                Rotation = worldTrs.Rotation,
                LossyScale = worldTrs.Scale,
                LocalPosition = localTrs.Position,
                LocalRotation = localTrs.Rotation,
                LocalScale = localTrs.Scale,
                Cell = new Vector3Int(x, y, z),
                Cells = cellsAndRotations.Select(t => t.Item1).ToArray(),
                CellRotation = rot,
                CellRotations = cellsAndRotations.Select(t => t.Item2).ToArray(),
            };
            if(grid is QuadMeshGrid quadMeshGrid)
            {
                instance.MeshDeformation = MeshUtils.GetDeformation(this, quadMeshGrid.SurfaceMesh, instance);
            }
            else if(grid is TriangleMeshGrid triangleMeshGrid)
            {
                instance.MeshDeformation = MeshUtils.GetDeformation(this, triangleMeshGrid.SurfaceMesh, instance);
            }
            return instance;
        }

        private void HandleComplete(TesseraGenerateOptions options, TesseraCompletion completion)
        {
            if(!completion.success)
            {
                if (completion.contradictionLocation != null)
                {
                    var loc = completion.contradictionLocation;
                    Debug.LogError($"Failed to complete generation, issue at tile {loc}");
                }
                else
                {
                    Debug.LogError("Failed to complete generation");
                }
                return;
            }

            ITesseraTileOutput to = null;
            if(options.onCreate != null)
            {
                to = new ForEachOutput(options.onCreate);
            }
            else
            {
                to = GetComponent<ITesseraTileOutput>() ?? new InstantiateOutput(transform);
            }

            to.UpdateTiles(completion);
        }

        /// <summary>
        /// Indicates the cell type of the tiles set up.
        /// </summary>
        public ICellType CellType => tiles.Select(x => x.tile).Where(x => x != null).FirstOrDefault()?.CellType ?? CubeCellType.Instance;

        public TesseraInitialConstraintBuilder GetInitialConstraintBuilder()
        {
            return new TesseraInitialConstraintBuilder(transform, GetGrid());
        }

        /// <summary>
        /// Utility function that instantiates a tile instance in the scene.
        /// This is the default function used when you do not pass <c>onCreate</c> to the Generate method.
        /// It is essentially the same as Unity's normal Instantiate method with extra features:
        /// * respects <see cref="TesseraTileBase.instantiateChildrenOnly"/>
        /// * applies mesh transformations (Pro only)
        /// </summary>
        /// <param name="instance">The instance being created.</param>
        /// <param name="parent">The game object to parent the new game object to. This does not affect the world position of the instance</param>
        /// <returns>The game objects created.</returns>
        public static GameObject[] Instantiate(TesseraTileInstance instance, Transform parent)
        {
            var transformsAndGameObjects = InstantiateUntransformed(instance, parent);
            var gameObjects = transformsAndGameObjects.Select(x => x.Item2).ToArray();
            if (instance.MeshDeformation != null)
            {
                var cell = instance.Cells.First();
                foreach (var (localTransform, go) in transformsAndGameObjects)
                {
                    // MeshDeformation maps vertices from tile space to generator space.
                    // We include some matrices so we can go from child space -> tile space -[deform]-> generator space -> go space
                    var meshDeformation = TRS.Local(go.transform).ToMatrix().inverse * instance.MeshDeformation * localTransform;
                    MeshUtils.TransformRecursively(go, meshDeformation);
                }
            }
            else
            {
                // Flip box transformations to stop Unity whining: "BoxColliders does not support negative scale or size."
                foreach (var go in gameObjects)
                {
                    var localScale = go.transform.localScale;
                    var flip = new Vector3(Math.Sign(localScale.x), Math.Sign(localScale.y), Math.Sign(localScale.z));
                    if (flip == Vector3.one)
                        continue;
                    foreach(var bc in go.GetComponentsInChildren<BoxCollider>())
                    {
                        bc.size = Vector3.Scale(flip, bc.size);
                    }
                }
            }
            return gameObjects;
        }


        private static (Matrix4x4, GameObject)[] InstantiateUntransformed(TesseraTileInstance instance, Transform parent)
        {
            var cell = instance.Cell;
            if (instance.Tile.instantiateChildrenOnly)
            {
                // These two methods are mostly equivalent, but we need to investigate which is actually faster in Unity
                if (true)
                {
                    var worldTransform = Matrix4x4.TRS(instance.Position, instance.Rotation, instance.LossyScale);
                    var localTransform = Matrix4x4.TRS(instance.LocalPosition, instance.LocalRotation, instance.LossyScale);
                    return instance.Tile.gameObject.transform.Cast<Transform>().Select(child =>
                    {
                        var childToInstance = instance.Tile.transform.worldToLocalMatrix * child.transform.localToWorldMatrix;
                        var local = new TRS(localTransform * childToInstance);
                        var world = new TRS(worldTransform * childToInstance);
                        var go = GameObject.Instantiate(child.gameObject, world.Position, world.Rotation, parent);
                        go.transform.localScale = local.Scale;
                        go.name = child.gameObject.name + $" ({cell.x}, {cell.y}, {cell.z})";
                        return (childToInstance, go);
                    }).ToArray();
                }
                /*
                else
                {
                    var go = GameObject.Instantiate(instance.Tile.gameObject, instance.Position, instance.Rotation, parent);
                    go.transform.localScale = instance.LocalScale;
                    var children = new List<GameObject>();
                    foreach (Transform child in go.transform)
                    {
                        children.Add(child.gameObject);
                        child.SetParent(parent);
                        child.name = child.name + $" ({cell.x}, {cell.y}, {cell.z})";
                    }
                    Destroy(go);
                    return children.Select(x => (Matrix4x4.identity, x)).ToArray();
                }
                */
            }
            else
            {
                var go = GameObject.Instantiate(instance.Tile.gameObject, instance.Position, instance.Rotation, parent);
                go.transform.localScale = instance.LocalScale;
                go.name = instance.Tile.gameObject.name + $" ({cell.x}, {cell.y}, {cell.z})";
                return new[] { (Matrix4x4.identity, go) };
            }
        }
    }
}