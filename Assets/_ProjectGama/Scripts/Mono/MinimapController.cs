using System;
using System.Collections;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class MinimapController : MonoBehaviour
    {
        public Material cameraBoxMaterial;

        public Camera minimap;
        
        public float lineWidth;

        public Color borderColor;

        public int borderZCoord = 0;

        public void Start()
        {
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

        private Vector3 GetCameraFrustumPoint(Vector3 position)
        {
            var positionRay = Camera.main.ScreenToWorldPoint(position);
            //RaycastHit2D hit;
            //Vector3 result = mapCollider.Raycast(positionRay, out hit, Camera.main.transform.position.y * 2) ? hit.point : new Vector3();

            return positionRay;
        }

        /*public void OnGUI()
        {
            //TODO posunout dolu do minimapy nejak
            
            Vector3 minViewportPoint = minimap.WorldToViewportPoint(GetCameraFrustumPoint(new Vector3(0f, 0f)));
            Vector3 maxViewportPoint = minimap.WorldToViewportPoint(GetCameraFrustumPoint(new Vector3(Screen.width, Screen.height)));

            float minX = minViewportPoint.x * Screen.width; // blbe, googlit
            float minY = minViewportPoint.y * Screen.height;

            float maxX = maxViewportPoint.x * Screen.width;
            float maxY = maxViewportPoint.y * Screen.height;
            
            DrawQuad(new Rect(minX, minY, maxX - minX, maxY - minY), Color.white);
        }
        
        void DrawQuad(Rect position, Color color) {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0,0,color);
            texture.Apply();
            GUI.skin.box.normal.background = texture;
            GUI.Box(position, GUIContent.none);
        }*/

        public void OnPostRender()
        {
            Vector3 minViewportPoint = minimap.WorldToViewportPoint(GetCameraFrustumPoint(new Vector3(0f, 0f)));
            Vector3 maxViewportPoint = minimap.WorldToViewportPoint(GetCameraFrustumPoint(new Vector3(Screen.width, Screen.height)));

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