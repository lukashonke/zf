using System;
using System.Collections;
using Assets._ProjectGama.Scripts.Util;
using Shapes;
using UnityEngine;
using UnityEngine.UI;
using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class MinimapController : MonoBehaviour
    {
        public Material cameraBoxMaterial;

        public Camera minimap;
        
        public float lineWidth;

        public Color borderColor;

        public int borderZCoord = 0;

        private RawImage minicameraRawImage;

        public float minimapRefreshDelaySec = 0.1f;
        
        public void Start()
        {
            minicameraRawImage = Gamesystem.Instance.MapEditor.minimapImageObject.GetComponent<RawImage>();

            minimap.enabled = false;
            StartCoroutine(UpdateCoroutine());
        }

        private IEnumerator UpdateCoroutine()
        {
            var update = new WaitForSecondsRealtime(minimapRefreshDelaySec);
            while (true)
            {
                minimap.Render();
                yield return update;
            }
        }

        public void Update()
        {
            // A finger on the HUD is no game click (the map ignores it), so the minimap reads it on its own.
            if (GamePointer.UiTouchHeld)
            {
                OnMinimapClick(GamePointer.UiTouchPosition);
            }
            else if (GamePointer.Left.IsPressed() && Gamesystem.Instance.MouseOverUi())
            {
                OnMinimapClick(GamePointer.Position);
            }
        }

        public void OnMinimapClick(Vector2 screen)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(minicameraRawImage.rectTransform,
                screen))
            {
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(minicameraRawImage.rectTransform, screen, null, out Vector2 localCursorPoint))
                {
                    Rect imageRectSize = minicameraRawImage.rectTransform.rect;
 
                    //localCursorPoint is the distance on x and y axis from the rect center point
                    //off we add the imageRectSize (by substracting because it's negative) which is the half size
                    //the rectangle so we can get the local coordinates x and y inside the rectangle
                    //then we divide them by the rectSize so we can get their ratios (between 0.0 - 1.0)
                    localCursorPoint.x = (localCursorPoint.x - imageRectSize.x) / imageRectSize.width;
                    localCursorPoint.y = (localCursorPoint.y - imageRectSize.y) / imageRectSize.height;
       
                    CastMiniMapRayToWorld(localCursorPoint);
                }
            }
        }

        private void CastMiniMapRayToWorld(Vector2 localCursor)
        {
            var miniMapRay = minimap.ScreenToWorldPoint(new Vector2(localCursor.x * minimap.pixelWidth,
                localCursor.y * minimap.pixelHeight));

            Gamesystem.Instance.CameraHolder.transform.position = new Vector3(miniMapRay.x, miniMapRay.y, Gamesystem.Instance.CameraHolder.transform.position.z); 
        }
    }
}