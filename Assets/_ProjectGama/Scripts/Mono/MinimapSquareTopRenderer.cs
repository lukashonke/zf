using System.Collections;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class MinimapSquareTopRenderer : MonoBehaviour
    {
        public Material cameraBoxMaterial;

        public Camera minimap;
        
        public float lineWidth;

        public Color borderColor;

        public int borderZCoord = 0;

        public Vector3 lastCameraPosition;

        public void Start()
        {
            minimap.enabled = false;
            StartCoroutine(UpdateCoroutine());
        }

        private WaitForSecondsRealtime update = new WaitForSecondsRealtime(0.05f);

        private IEnumerator UpdateCoroutine()
        {
            while (true)
            {
                if (ShouldRerender())
                {
                    minimap.Render();
                }
                yield return update;
            }
        }

        private bool ShouldRerender()
        {
            var newPos = Gamesystem.Instance.CameraHolder.transform.position;

            if (Utils.Dist2(newPos, lastCameraPosition) > 0.1f)
            {
                lastCameraPosition = newPos;
                return true;
            }

            return false;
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