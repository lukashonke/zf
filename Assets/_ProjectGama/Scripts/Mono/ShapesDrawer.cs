using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shapes;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class ShapesDrawer : MonoBehaviour
    {
        public static List<DrawRequest> cameraRequests = new List<DrawRequest>();
        public static List<DrawRequest> gizmosRequests = new List<DrawRequest>();

        public void OnEnable()
        {
            Camera.onPostRender += DrawShapes;
        }

        public void OnDisable()
        {
            Camera.onPostRender -= DrawShapes;
        }

        public static void Draw(Action action, float duration, GameObject go, bool gizmos=true)
        {
            var req = new DrawRequest()
            {
                action = action,
                go = go,
                duration = duration,
                gizmos = gizmos,
                until = Time.time + duration
            };

            if (gizmos)
            {
                gizmosRequests.Add(req);
            }
            else
            {
                cameraRequests.Add(req);
            }
        }

        private List<DrawRequest> Draw(List<DrawRequest> drawnRequests)
        {
            if (drawnRequests.Count > 0)
            {
                bool deleteAny = false;
                foreach (var request in drawnRequests)
                {
                    if (request.go != null && request.until > Time.time)
                    {
                        try
                        {
                            request.action();
                        }
                        catch (Exception) // ignore
                        {
                        }
                    }
                    else
                    {
                        deleteAny = true;
                    }
                }

                if (deleteAny)
                {
                    drawnRequests = drawnRequests.Where(r => r.until > Time.time && r.go != null).ToList();
                }
            }

            return drawnRequests;
        }

        public void DrawShapes(Camera camera)
        {
            cameraRequests = Draw(cameraRequests);
        }

        public void OnDrawGizmos()
        {
            gizmosRequests = Draw(gizmosRequests);
        }
    }

    public struct DrawRequest
    {
        public Action action;
        public float duration;
        public bool gizmos;
        public GameObject go;

        public float until;
    }
}
