using DeBroglie;
using DeBroglie.Constraints;
using DeBroglie.Models;
using DeBroglie.Topo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

namespace Tessera
{

    /**
     * Holds the actual implementation of the genreation
     * In a format that is appropriate to run in threads.
     * I.e. all relevant GameObject properties have been copied into POCOs
     */
    internal class TesseraGeneratorHelper
    {

        // Configuration.
        // This is all loaded from TesseraGenerator
        private TesseraGeneratorHelperOptions options;
        TesseraPalette palette;
        TileModel model;
        TileModelInfo tileModelInfo;
        IGrid grid;
        Action<string, float> progress;
        Action<ITopoArray<ISet<ModelTile>>> progressTiles;

        // State. This is intialized in Setup()
        ITopology topology; //< Topology before masking by intiial constraint. 1:1 with grid
        ITopology maskedTopology; //< Topology after masking by intiial constraint. 1:1 with propagator
        DeBroglie.Resolution lastStatus;
        TilePropagator propagator;

        private bool isInitialized;

        // TODO: Record some timings here

        public TesseraGeneratorHelper(
            TesseraGeneratorHelperOptions options)
        {
            this.options = options;
            this.palette = options.palette;
            this.tileModelInfo = options.tileModelInfo;
            this.grid = options.grid;
            this.progress = options.progress;
            this.progressTiles = options.progressTiles;
        }

        public TilePropagator Propagator => propagator;

        public IGrid Grid => grid;

        public void FullRun()
        {
            Init();
            CreatePropagator();
            Setup();
            Run();
        }

        internal void Init()
        {
            progress?.Invoke("Initializing", 0.0f);
            if(!isInitialized)
            {
                isInitialized = true;
                model = DeBroglieUtils.GetTileModel(grid, tileModelInfo, palette);
            }
        }

        internal void CreatePropagator()
        {
            progress?.Invoke("Creating propagator", 0.0f);
            topology = DeBroglieUtils.GetTopology(grid);

            maskedTopology = GetMaskedTopology();

            var propagatorOptions = new TilePropagatorOptions
            {
                BackTrackDepth = options.backtrack ? -1 : 0,
                RandomDouble = options.xororng.NextDouble,
                Constraints = options.constraints.ToArray(),
                ModelConstraintAlgorithm = (DeBroglie.Wfc.ModelConstraintAlgorithm)options.algorithm,
            };
            propagator = new TilePropagator(model, maskedTopology, propagatorOptions);
            lastStatus = DeBroglie.Resolution.Undecided;

            CheckStatus("Failed to initialize propagator");
        }


        // Construct the propagator
        internal void Setup()
        {
            progress?.Invoke("Setting up", 0.0f);

            ApplyInitialConstraintsAndSkybox();
            BanBigTiles();
        }

        ITopology GetMaskedTopology()
        {
            var mask = TesseraInitialConstraintHelper.GetMask(grid, topology, options.initialConstraints);
            return topology.WithMask(mask);
        }


        private void Run()
        {
            CheckStatus("Propagator is not ready to run");


            {
                var lastProgress = DateTime.Now;
                var progressResolution = TimeSpan.FromSeconds(0.1);
                var stepCount = 0;
                while (propagator.Status == DeBroglie.Resolution.Undecided)
                {
                    options.cancellationToken.ThrowIfCancellationRequested();
                    if (lastProgress + progressResolution < DateTime.Now)
                    {
                        lastProgress = DateTime.Now;
                        progress?.Invoke("Generating", (float)propagator.GetProgress());
                        progressTiles?.Invoke(propagator.ToValueSets<ModelTile>());
                    }
                    propagator.Step();
                    stepCount += 1;
                    if(options.stepLimit > 0 && stepCount >= options.stepLimit)
                    {
                        propagator.SetContradiction();
                        CheckStatus("Propagator reached step limit");
                    }
                }
            }
        }


        private void ApplyInitialConstraintsAndSkybox()
        {
            var mask = maskedTopology.Mask;

            var initialConstraintHelper = new TesseraInitialConstraintHelper(propagator, grid, tileModelInfo, palette);

            foreach (var ic in options.initialConstraints)
            {
                initialConstraintHelper.Apply(ic);
                CheckStatus($"Contradiction after setting initial constraint {ic.Name}.");
            }
            CheckStatus("Contradiction after setting initial constraints.");

            // Apply skybox (if any)
            if (options.skyBox != null)
            {
                var skyBoxFaceDetailsByFaceDir = grid.CellType.GetFaceDirs().ToDictionary(x => x, x => {
                    var ix = grid.CellType.Invert(x);
                    return options.skyBox.faceDetails.FirstOrDefault(f => f.faceDir == x).faceDetails ??
                        // For triangles, try the inverse direction
                        options.skyBox.faceDetails.FirstOrDefault(f => f.faceDir == ix).faceDetails ??
                        throw new Exception($"Couldn't find skybox for direction {x}");
                });
                foreach(var cell in grid.GetCells())
                {
                    foreach(var faceDir in grid.GetValidFaceDirs(cell))
                    {
                        if (!grid.TryMove(cell, faceDir, out var destCell, out var _, out var _) || !grid.InBounds(destCell))
                        {
                            // Edge of grid (unmasked)
                            initialConstraintHelper.FaceConstrain2(cell, faceDir, skyBoxFaceDetailsByFaceDir[faceDir]);
                        }
                    }
                }
            }
            CheckStatus("Contradiction after setting initial constraints and skybox.");
        }

        private IEnumerable<(Vector3Int, CellFaceDir)> GetBorders()
        {
            // TODO: Could special case for regular grids
            foreach (var cell in Grid.GetCells())
            {
                foreach(var d in Grid.GetValidFaceDirs(cell))
                {
                    if (!grid.TryMove(cell, d, out var cell2, out var _, out var _) || !grid.InBounds(cell2))
                    {
                        yield return (cell, d);
                    }
                }
            }
        }

        // As big tiles are split into smaller tiles before sending to DeBroglie, 
        // the generation can make big tiles that overhang the boundary of the generation area.
        // This bans such setups.
        private void BanBigTiles()
        {
            var internalAdjacenciesByFaceDir = tileModelInfo.InternalAdjacencies
                .ToLookup(t => t.GridDir, t => t.Src);
            foreach (var (p, faceDir) in GetBorders())
            {
                foreach (var t in internalAdjacenciesByFaceDir[faceDir])
                {
                    propagator.Ban(p.x, p.y, p.z, t);
                }
            }
            CheckStatus("Contradiction after removing big tiles overlapping edges.");
        }

        // TODO: This should return via TesseraCompletion rather than logging
        private void CheckStatus(string s)
        {
            if (lastStatus != DeBroglie.Resolution.Contradiction && propagator.Status == DeBroglie.Resolution.Contradiction)
            {
                lastStatus = propagator.Status;
                Debug.LogWarning(s);
            }
        }
    }
}
