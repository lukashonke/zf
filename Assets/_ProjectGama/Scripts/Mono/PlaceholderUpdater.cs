using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class PlaceholderUpdater : MonoBehaviour
    {
        public Func<Vector3, Vector3, List<Vector3Int>> visualiseTilesFunc;
        public Color? visualiseTilesColor;
        public Func<Vector3, Vector3, List<Action>> visualiseShapesFunc;

        public Action onStart;
        public Action onEnd;
        public Action<Vector3> onUpdate;

        public Func<Vector3, Vector3Int[]> effectingTilesFunc;

        public void Awake()
        {
            StartCoroutine(PlaceholderTilesUpdateCoroutine());
            StartCoroutine(PlaceholderShapesUpdateCoroutine());

            onStart?.Invoke();
        }

        public void Start()
        {
            if (effectingTilesFunc != null)
            {
                Gamesystem.Instance.TileNotifier.AddTemporaryBuildingIndicators(this);
            }
        }

        private Vector3Int previousTile;
        private float nextUpdate;
        private float updateInterval = 1f;

        private IEnumerator PlaceholderTilesUpdateCoroutine()
        {
            yield return new WaitForSecondsRealtime(.1f);

            var waiter = new WaitForSecondsRealtime(.1f);

            while (true)
            {
                var position = Gamesystem.Instance.StructuresTilemap.WorldToCell(this.transform.position);

                if (position != previousTile || Time.unscaledTime > nextUpdate)
                {
                    nextUpdate = Time.unscaledTime + updateInterval;

                    previousTile = position;

                    VisualiseTiles();
                }

                yield return null;
                //yield return waiter;
            }
        }

        private IEnumerator PlaceholderShapesUpdateCoroutine()
        {
            yield return new WaitForSecondsRealtime(.1f);

            while (true)
            {
                VisualiseShapes();

                onUpdate?.Invoke(transform.position);

                yield return null;
            }
        }

        private List<string> tileIds = new List<string>();
        private List<string> shapeIds = new List<string>();

        void OnDisable()
        {
            UnvisualiseTiles();
            UnvisualiseShapes();

            onEnd?.Invoke();

            if (effectingTilesFunc != null)
            {
                Gamesystem.Instance.TileNotifier.RemoveTemporaryBuildingIndicator(this);
            }
        }

        private void UnvisualiseTiles()
        {
            if (tileIds.Any())
            {
                foreach (string id in tileIds)
                {
                    ShapesDrawer.Remove(id, false);
                }
            }
        }

        private void UnvisualiseShapes()
        {
            if (shapeIds.Any())
            {
                foreach (string id in shapeIds)
                {
                    ShapesDrawer.Remove(id, false);
                }
            }
        }

        private void VisualiseShapes()
        {
            if (visualiseShapesFunc == null) return;

            UnvisualiseShapes();

            var actions = visualiseShapesFunc(this.transform.position, Utils.GetHeading(this.transform));

            string id = "visualiseshapesplaceholder";
            int index = 0;

            foreach (var action in actions)
            {
                ShapesDrawer.Draw(action, 0.2f, this.gameObject, false, (id + index));

                shapeIds.Add((id + index));

                index++;
            }
        }

        private void VisualiseTiles()
        {
            if (visualiseTilesFunc == null) return;

            UnvisualiseTiles();

            var tiles = visualiseTilesFunc(this.transform.position, Utils.GetHeading(this.transform));

            string id = "visualisetilesplaceholder";
            int index = 0;

            var tilemap = Gamesystem.Instance.StructuresTilemap;

            var size = new Vector3(0.3f, 0.3f);
            var color = visualiseTilesColor ?? new Color(0.1509879f, 0.3007129f, 0.8207547f, 0.4039216f);

            foreach (Vector3Int tile in tiles)
            {
                var min = tilemap.CellToWorld(tile);

                var center = (Vector2) (TilemapUtils.TileCenter(tile, Gamesystem.Instance.StructuresTilemap) - (size / 2f));

                ShapesDrawer.Draw(() => Shapes.Draw.Rectangle(new Rect(center, size), .1f, color), 1.1f, this.gameObject, false, (id + index));

                tileIds.Add((id + index));

                index++;
            }
        }
    }
}
