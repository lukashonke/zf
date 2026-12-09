using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shapes;
using Sirenix.Utilities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class ShapesDrawer : MonoBehaviour
    {
        public static HashSet<DrawRequest> cameraRequests = new HashSet<DrawRequest>();
        public static HashSet<DrawRequest> gizmosRequests = new HashSet<DrawRequest>();

        public void OnEnable()
        {
            Camera.onPostRender += DrawShapes;
        }

        public void OnDisable()
        {
            Camera.onPostRender -= DrawShapes;
        }

        public static void Remove(string id, bool gizmos=true)
        {
            if (gizmos)
            {
                gizmosRequests.RemoveWhere(g => g.id == id);
            }
            else
            {
                cameraRequests.RemoveWhere(g => g.id == id);
            }
        }

        public static void Draw(Action action, float duration, GameObject go, bool gizmos=true, string id=null)
        {
            var req = new DrawRequest()
            {
                action = action,
                go = go,
                duration = duration,
                gizmos = gizmos,
                until = Time.unscaledTime + duration,
                id = id ?? Guid.NewGuid().ToString()
            };

            if (gizmos)
            {
                if (gizmosRequests.Contains(req))
                {
                    gizmosRequests.Remove(req);
                }

                gizmosRequests.Add(req);
            }
            else
            {
                if (cameraRequests.Contains(req))
                {
                    cameraRequests.Remove(req);
                }

                cameraRequests.Add(req);
            }
        }

        private HashSet<DrawRequest> Draw(HashSet<DrawRequest> drawnRequests)
        {
            if (drawnRequests.Count > 0)
            {
                bool deleteAny = false;
                foreach (var request in drawnRequests)
                {
                    if (request.go != null && request.until > Time.unscaledTime)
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
                    drawnRequests = System.Linq.Enumerable.ToHashSet(drawnRequests.Where(r => r.until > Time.unscaledTime && r.go != null));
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
        public string id;

        public Action action;
        public float duration;
        public bool gizmos;
        public GameObject go;

        public float until;

        public bool Equals(DrawRequest other)
        {
            return id == other.id;
        }

        public override bool Equals(object obj)
        {
            return obj is DrawRequest other && Equals(other);
        }

        public override int GetHashCode()
        {
            return (id != null ? id.GetHashCode() : 0);
        }
    }
}
