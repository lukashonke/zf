using System;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class PathIndicator : MonoBehaviour
    {
        public ABPath path;

        public Action<ABPath> pathFinishedCallback;

        public float speed = 3;
        
        private bool reachedEndOfPath;
        public float nextWaypointDistance = 1f;
        private int currentWaypoint = 0;
        
        //TODO move in GamaPathJob
        
        public void FixedUpdate()
        {
            if (path == null)
            {
                return;
            }

            reachedEndOfPath = false;

            float distanceToWaypoint;
            while (true)
            {
                // If you want maximum performance you can check the squared distance instead to get rid of a
                // square root calculation. But that is outside the scope of this tutorial.
                distanceToWaypoint = Utils.Dist2(transform.position, path.vectorPath[currentWaypoint]);
                if (distanceToWaypoint < nextWaypointDistance ) 
                {
                    // Check if there is another waypoint or if we have reached the end of the path
                    if (currentWaypoint + 1 < path.vectorPath.Count) 
                    {
                        currentWaypoint++;
                    }
                    else
                    {
                        reachedEndOfPath = true;
                        pathFinishedCallback(path);
                        path = null;
                        Destroy(this.gameObject);
                        break;
                    }
                } 
                else 
                {
                    break;
                }
            }

            if (path != null)
            {
                Vector3 dir = (path.vectorPath[currentWaypoint] - transform.position).normalized;
                Vector3 velocity = dir * speed * Time.fixedDeltaTime;

                transform.position += velocity;
            }
        }
    }
}