using System;
using System.Collections;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using UnityEngine.UI;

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
        
        public void Start()
        {
            minicameraRawImage = Gamesystem.Instance.MapEditor.minimapImageObject.GetComponent<RawImage>();

            minimap.enabled = false;
            StartCoroutine(UpdateCoroutine());
        }

        private WaitForSecondsRealtime update = new WaitForSecondsRealtime(0.1f);

        private IEnumerator UpdateCoroutine()
        {
            while (true)
            {
                minimap.Render();
                yield return update;
            }
        }

        public void Update()
        {
            if (Input.GetMouseButton(0) && Gamesystem.Instance.MouseOverUi())
            {
                OnMinimapClick();
            }
        }
        public void OnMinimapClick()
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(minicameraRawImage.rectTransform,
                Input.mousePosition))
            {
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(minicameraRawImage.rectTransform, Input.mousePosition, null, out Vector2 localCursorPoint))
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

        public void OnGUI()
        {
            Vector3 minViewportPoint = (minimap.WorldToScreenPoint(Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f))));
            Vector3 maxViewportPoint = (minimap.WorldToScreenPoint(Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height))));
            
            float minX = minViewportPoint.x;
            float minY = Screen.height - minViewportPoint.y;

            float maxX = maxViewportPoint.x;
            float maxY = Screen.height - maxViewportPoint.y;
            
            //DrawQuad(new Rect((minX), minY, 10, 10), Color.blue);
            //DrawQuad(new Rect((maxX), maxY, 10, 10), Color.red);
        }
        
        void DrawQuad(Rect position, Color color) 
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0,0,color);
            texture.Apply();
            GUI.skin.box.normal.background = texture;
            GUI.Box(position, GUIContent.none);
        }

        public void OnPostRender()
        {
            Vector3 minViewportPoint = minimap.WorldToViewportPoint(Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f)));
            Vector3 maxViewportPoint = minimap.WorldToViewportPoint(Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height)));

            float minX = minViewportPoint.x;
            float minY = minViewportPoint.y;

            float maxX = maxViewportPoint.x;
            float maxY = maxViewportPoint.y;

            GL.PushMatrix();
            {
                cameraBoxMaterial.SetPass(0);
                GL.LoadOrtho();

                GL.Begin(GL.QUADS);
                GL.Color(borderColor);
                {
                    GL.Vertex(new Vector3(minX, minY + lineWidth, borderZCoord));
                    GL.Vertex(new Vector3(minX, minY - lineWidth, borderZCoord));
                    GL.Vertex(new Vector3(maxX, minY - lineWidth, borderZCoord));
                    GL.Vertex(new Vector3(maxX, minY + lineWidth, borderZCoord));


                    GL.Vertex(new Vector3(minX + lineWidth, minY, borderZCoord));
                    GL.Vertex(new Vector3(minX - lineWidth, minY, borderZCoord));
                    GL.Vertex(new Vector3(minX - lineWidth, maxY, borderZCoord));
                    GL.Vertex(new Vector3(minX + lineWidth, maxY, borderZCoord));

                    GL.Vertex(new Vector3(minX, maxY + lineWidth,  borderZCoord));
                    GL.Vertex(new Vector3(minX, maxY - lineWidth, borderZCoord));
                    GL.Vertex(new Vector3(maxX, maxY - lineWidth, borderZCoord));
                    GL.Vertex(new Vector3(maxX, maxY + lineWidth, borderZCoord));

                    GL.Vertex(new Vector3(maxX + lineWidth, minY, borderZCoord));
                    GL.Vertex(new Vector3(maxX - lineWidth, minY, borderZCoord));
                    GL.Vertex(new Vector3(maxX - lineWidth, maxY, borderZCoord));
                    GL.Vertex(new Vector3(maxX + lineWidth, maxY, borderZCoord));

                }
                GL.End();
            }
            GL.PopMatrix();
        }
    }
}