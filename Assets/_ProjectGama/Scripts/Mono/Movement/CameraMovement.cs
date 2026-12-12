using UnityEngine;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.UI;

namespace Assets._ProjectGama.Scripts.Mono.Movement
{
    /// <summary>
    /// player camera movement script + zoom in out. Handles controls, mouse wheel, etc.
    /// </summary>
    public class CameraMovement : MonoBehaviour
    {
        public float scrollSpeed = 0.3f;

        public float edgeScrollSpeed = 10f;
        public int followSpeed = 2;

        public float minZoom = 4;
        public float maxZoom = 25;

        public float initialZoom = 8;
        [Tooltip("Starting zoom on a phone (the phone UI profile) whose screen is 2.45 inches high (1080 px at 440 dpi): closer than initialZoom, so units are big enough to tap. Taller screens start further out, so units are the same size on every screen.")]
        public float phoneInitialZoom = 5;

        /// <summary>Screen height <see cref="phoneInitialZoom"/> is for, in inches: a phone in landscape.</summary>
        private const float PhoneReferenceInches = 1080f / 440f;
        public float initialCameraZ = -20;
        public float cameraZPerZoomUnit = 0.25f;

		public GameObject objectToFollow;

        private bool freeView;

        public void Awake()
        {
            Camera.main.orthographicSize = UiProfile.IsPhone
                ? Mathf.Clamp(phoneInitialZoom * Screen.height / UiProfile.Dpi / PhoneReferenceInches, minZoom, maxZoom)
                : initialZoom;
            zoomedScreenHeight = Screen.height;
			Camera.main.gameObject.transform.position = new Vector3(Camera.main.gameObject.transform.position.x, Camera.main.gameObject.transform.position.y, initialCameraZ);
		}

        public void Update()
        {
            KeepZoomOnResize();

            if (GamePointer.Source == PointerSource.Touch)
            {
                MoveByTouch();
                return;
            }

            if (freeView && (GamePointer.Left.IsPressed() || GamePointer.Right.IsPressed()))
			{
				freeView = false;
			}

            if (Gamesystem.Instance.MouseOverUi())
            {
                return;
            }

            // prostredni tlacitko stisknuty
			if (GamePointer.Middle.IsPressed())
			{
				freeView = true;

		        // The old "Mouse X" / "Mouse Y" axes: the mouse delta times their sensitivity 0.1, no smoothing.
		        var mouseDelta = GameInput.PointerDelta.ReadValue<Vector2>() * 0.1f;
		        float mouseX = mouseDelta.x;
		        float mouseY = mouseDelta.y;

		        Vector3 cameraPos = new Vector3(-mouseX, -mouseY, 0);

		        float zoomBoost = Mathf.Max(1f, Camera.main.orthographicSize/10);

				transform.position += cameraPos * scrollSpeed * zoomBoost;
	        }
	        else
	        {
		        if (GameInput.Scroll.ReadValue<float>() > 0)
		        {
                    if (Camera.main.orthographicSize >= minZoom)
                    {
                        Camera.main.orthographicSize -= 1;
                        Camera.main.gameObject.transform.position = new Vector3(Camera.main.gameObject.transform.position.x, Camera.main.gameObject.transform.position.y, Camera.main.gameObject.transform.position.z + cameraZPerZoomUnit);
					}
		        }
				if (GameInput.Scroll.ReadValue<float>() < 0)
				{
                    if (Camera.main.orthographicSize <= maxZoom)
                    {
                        Camera.main.orthographicSize += 1;
                        Camera.main.gameObject.transform.position = new Vector3(Camera.main.gameObject.transform.position.x, Camera.main.gameObject.transform.position.y, Camera.main.gameObject.transform.position.z - cameraZPerZoomUnit);
					}
				}

				if (objectToFollow != null && !freeView)
				{
					Vector3 pos = objectToFollow.transform.position;
					pos.z = -10;

					transform.position = Vector3.Lerp(transform.position, pos, followSpeed * Time.deltaTime);
				}

				// Do camera movement by mouse position
		        if (GameInput.CameraLeft.IsPressed())
		        {
			        transform.Translate(Vector3.right*-edgeScrollSpeed*Time.deltaTime);
		        }
		        if (GameInput.CameraRight.IsPressed())
		        {
			        transform.Translate(Vector3.right * edgeScrollSpeed * Time.deltaTime);
		        }
		        if (GameInput.CameraDown.IsPressed())
		        {
			        transform.Translate(Vector3.up * -edgeScrollSpeed * Time.deltaTime);
		        }
		        if (GameInput.CameraUp.IsPressed())
		        {
					transform.Translate(Vector3.up * edgeScrollSpeed * Time.deltaTime);
		        }
	        }
        }

        /// <summary>
        /// Touch: the map follows the fingers (the world point under them stays under them) and a pinch zooms around
        /// its centre within minZoom..maxZoom. The view centre stays on the map.
        /// </summary>
        private void MoveByTouch()
        {
            var cam = Camera.main;
            if (cam == null) return;

            if (GamePointer.TryGetPan(out var delta))
            {
                var worldPerPixel = 2f * cam.orthographicSize / Screen.height;
                transform.position -= new Vector3(delta.x, delta.y, 0) * worldPerPixel;
            }

            if (GamePointer.TryGetZoom(out var ratio, out var center))
            {
                var before = cam.ScreenToWorldPoint(center);
                var size = Mathf.Clamp(cam.orthographicSize * ratio, minZoom, maxZoom);
                var change = size - cam.orthographicSize;
                cam.orthographicSize = size;
                // The same camera height per zoom unit as the mouse wheel.
                cam.transform.position += new Vector3(0, 0, -change * cameraZPerZoomUnit);
                var after = cam.ScreenToWorldPoint(center);
                transform.position += new Vector3(before.x - after.x, before.y - after.y, 0);
            }

            var bounds = MapBounds();
            if (bounds.HasValue)
            {
                var b = bounds.Value;
                var p = transform.position;
                transform.position = new Vector3(Mathf.Clamp(p.x, b.min.x, b.max.x), Mathf.Clamp(p.y, b.min.y, b.max.y), p.z);
            }
        }

        /// <summary>Screen height the zoom was set for, in pixels.</summary>
        private int zoomedScreenHeight;

        /// <summary>
        /// A phone's window changes height when a foldable folds or unfolds, rotates or enters split screen: keep the
        /// world's size on screen (world units per pixel), so a larger window shows more of the map instead of larger
        /// units. The desktop keeps its zoom.
        /// </summary>
        private void KeepZoomOnResize()
        {
            var screenHeight = Screen.height;
            if (screenHeight == zoomedScreenHeight) return;
            var cam = Camera.main;
            if (cam != null && zoomedScreenHeight > 0 && UiProfile.IsPhone)
            {
                var size = Mathf.Clamp(cam.orthographicSize * screenHeight / zoomedScreenHeight, minZoom, maxZoom);
                cam.transform.position += new Vector3(0, 0, -(size - cam.orthographicSize) * cameraZPerZoomUnit);
                cam.orthographicSize = size;
            }

            zoomedScreenHeight = screenHeight;
        }

        private Bounds? mapBounds;

        private Bounds? MapBounds()
        {
            if (mapBounds.HasValue) return mapBounds;
            var gamesystem = Gamesystem.Instance;
            if (gamesystem == null) return null;

            Bounds? result = null;
            foreach (var tilemap in new[] { gamesystem.GroundTilemap, gamesystem.MapGenTilemap })
            {
                if (tilemap == null || tilemap.cellBounds.size.x <= 0) continue;
                var world = new Bounds(tilemap.transform.TransformPoint(tilemap.localBounds.center), tilemap.transform.TransformVector(tilemap.localBounds.size));
                if (result.HasValue)
                {
                    var r = result.Value;
                    r.Encapsulate(world);
                    result = r;
                }
                else
                {
                    result = world;
                }
            }

            mapBounds = result;
            return result;
        }
    }
}
