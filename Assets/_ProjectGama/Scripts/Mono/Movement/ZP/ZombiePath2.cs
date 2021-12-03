using System;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using Pathfinding;
using Pathfinding.RVO;
using Pathfinding.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Movement.ZP
{
    /// <summary>
    /// Main movement script for all game entities
    /// Complex and took a long time to get it right. 
    /// </summary>
    public class ZombiePath2 : MonoBehaviour
    {
        // references
        private Transform tr;
        private Seeker seeker;
        private Rigidbody2D rb;
        private Character character;
        private RVOController rvoController;

        // private fields
        private Path path;
        private bool startHasRun = false;
        private bool waitingForPathCalculation = false;
        private bool reachedEndOfPath;
        public PathInterpolator interpolator = new PathInterpolator();

        private Vector3 prevPosition1;
        private Vector3 prevPosition2;
        protected float lastDeltaTime;
        protected int prevFrame;

        // configs
        public float maxSpeed = 1f;
        public float endReachedDistance = 0.2f;
        public float pickNextWaypointDist = 0.6f;
        public bool enableRotation = true;
        public bool canMove = true;
        public bool constrainInsideGraph = false;

        private int currentWaypoint = 0;

        private float nextRunTime;

        public bool CanMoveByItself()
        {
            return rb.velocity.sqrMagnitude < 0.05f && character.aiMovementBlockedUntil < Time.time && character.CanMoveByItself();
        }

        //private float lastTime;

        protected virtual void FixedUpdate() 
        {
            //TODO swarming movement?
            /*if (PerformanceSettings.throttleMovement)
            {
                if (Time.time < nextRunTime)
                {
                    return;
                }
                else
                {
                    nextRunTime = Time.time + PerformanceSettings.throttleMovementInterval;
                }
            }*/

            
            
            if (canMove && path != null/*interpolator.valid*/ && CanMoveByItself()) 
            {
                var pos = rb.position;

                //float delta;

                /*if (PerformanceSettings.throttleMovement)
                {
                    delta = Time.time - lastTime;
                }
                else
                {*/
                    float delta = Time.fixedDeltaTime;
                //}
                
                lastDeltaTime = delta;

                //MovementUpdate(delta, out nextPosition, out nextRotation);

                float distanceToWaypoint;

                var prevTargetReached = reachedEndOfPath;

                while (true) 
                {
                    // If you want maximum performance you can check the squared distance instead to get rid of a
                    // square root calculation. But that is outside the scope of this tutorial.
                    distanceToWaypoint = Utils.Dist2(pos, path.vectorPath[currentWaypoint]);
                    if (distanceToWaypoint < pickNextWaypointDist) 
                    {
                        // Check if there is another waypoint or if we have reached the end of the path
                        if (currentWaypoint + 1 < path.vectorPath.Count) 
                        {
                            currentWaypoint++;
                        } 
                        else 
                        {
                            if (distanceToWaypoint < endReachedDistance)
                            {
                                // Set a status variable to indicate that the agent has reached the end of the path.
                                // You can use this to trigger some special code if your game requires that.
                                reachedEndOfPath = true;
                            }
                            break;
                        }
                    }
                    else 
                    {
                        break;
                    }
                }

                if (!reachedEndOfPath)
                {
                    Vector3 direction = (path.vectorPath[currentWaypoint] - ToWorld(pos)).normalized;
                    Vector3 desiredVelocity = direction * maxSpeed;

                    //Debug.DrawLine(pos, path.vectorPath[currentWaypoint], Color.blue);

                    var desiredPosition = position + desiredVelocity;

                    //Debug.DrawLine(pos, desiredPosition, Color.blue);

                    Vector3 moveDelta;
                    if (rvoController != null && rvoController.enabled)
                    {
                        rvoController.SetTarget(desiredPosition, maxSpeed, maxSpeed * 1.2f);
                        moveDelta = rvoController.CalculateMovementDelta(position, delta);
                    }
                    else
                    {
                        moveDelta = desiredVelocity * delta;
                    }

                    //ClampToNavmesh(desiredPosition);

                    if (enableRotation)
                    {
                        character.SetRotationTarget(desiredPosition);
                    }

                    rb.MovePosition(pos + ToPlane(moveDelta));
                }
                else
                {
                    if (distanceToWaypoint > 2f) // almost there, but then suddenly not - cancel path
                    {
                        path.Release(this);
                        path = null;
                        return;
                    }

                    var diff = distanceToWaypoint / endReachedDistance;
                    var slowdown = CalculateSlowdown(diff);

                    if (!prevTargetReached)
                    {
                        OnTargetReached();
                    }

                    if (slowdown > 0.01f)
                    {
                        Vector3 direction = (path.vectorPath[currentWaypoint] - ToWorld(pos)).normalized;
                        var desiredSpeed = maxSpeed * slowdown;
                        Vector3 desiredVelocity = direction * desiredSpeed;

                        var desiredPosition = position + desiredVelocity;

                        Vector3 moveDelta;
                        if (rvoController != null && rvoController.enabled)
                        {
                            rvoController.SetTarget(desiredPosition, desiredSpeed, desiredSpeed * 1.2f);
                            moveDelta = rvoController.CalculateMovementDelta(position, delta);
                        }
                        else
                        {
                            moveDelta = desiredVelocity * delta;
                        }

                        ClampToNavmesh(desiredPosition);

                        if (enableRotation)
                        {
                            character.SetRotationTarget(desiredPosition);
                        }

                        rb.MovePosition(pos + ToPlane(moveDelta));
                    }
                    else
                    {
                        path.Release(this);
                        path = null;
                    }
                }
            }
            
            //lastTime = Time.time;

            UpdateVelocity();
        }

        private float CalculateSlowdown(float diff)
        {
            var x = Mathf.Clamp01(diff);

            return (float) (Math.Abs(x - 1) < 0.0001f ? 1 : 1 - Math.Pow(2, -10 * x));
        }

        protected void UpdateVelocity () 
        {
            var currentFrame = Time.frameCount;

            if (currentFrame != prevFrame) prevPosition2 = prevPosition1;
            prevPosition1 = position;
            prevFrame = currentFrame;
        }

        public void Start()
        {
            startHasRun = true;
            Init();
        }

        public void SetPath (Path path) 
        {
            if (path == null) 
            {
                CancelCurrentPathRequest();
                ClearPath();
            } 
            else if (path.PipelineState == PathState.Created) 
            {
                waitingForPathCalculation = true;
                seeker.CancelCurrentPathRequest();
                seeker.StartPath(path);
            } 
            else if (path.PipelineState == PathState.Returned) 
            {
                // Path has already been calculated

                // We might be calculating another path at the same time, and we don't want that path to override this one. So cancel it.
                if (seeker.GetCurrentPath() != path)
                {
                    seeker.CancelCurrentPathRequest();
                }
                else throw new System.ArgumentException("If you calculate the path using seeker.StartPath then this script will pick up the calculated path anyway as it listens for all paths the Seeker finishes calculating. You should not call SetPath in that case.");

                OnPathComplete(path);
            } 
            else 
            {
                // Path calculation has been started, but it is not yet complete. Cannot really handle this.
                throw new System.ArgumentException("You must call the SetPath method with a path that either has been completely calculated or one whose path calculation has not been started at all. It looks like the path calculation for the path you tried to use has been started, but is not yet finished.");
            }
        }

        protected void CancelCurrentPathRequest () 
        {
            waitingForPathCalculation = false;
            // Abort calculation of the current path
            if (seeker != null) seeker.CancelCurrentPathRequest();
        }

        protected void OnPathComplete (Path newPath) 
        {
			ABPath p = newPath as ABPath;

			if (p == null) throw new System.Exception("This function only handles ABPaths, do not use special path types");

			waitingForPathCalculation = false;

            currentWaypoint = 0;

			// Increase the reference count on the new path.
			// This is used for object pooling to reduce allocations.
			p.Claim(this);

			// Path couldn't be calculated of some reason.
			// More info in p.errorLog (debug string)
			if (p.error) {
				p.Release(this);
				return;
			}

			// Release the previous path.
			if (path != null) path.Release(this);

			// Replace the old path
			path = p;

			// Make sure the path contains at least 2 points
			if (path.vectorPath.Count == 1) path.vectorPath.Add(path.vectorPath[0]);
			interpolator.SetPath(path.vectorPath);

			// Reset some variables
			reachedEndOfPath = false;

			// Simulate movement from the point where the path was requested
			// to where we are right now. This reduces the risk that the agent
			// gets confused because the first point in the path is far away
			// from the current position (possibly behind it which could cause
			// the agent to turn around, and that looks pretty bad).
			interpolator.MoveToLocallyClosestPoint((position + p.originalStartPoint) * 0.5f);
			interpolator.MoveToLocallyClosestPoint(position);

			// Update which point we are moving towards.
			// Note that we need to do this here because otherwise the remainingDistance field might be incorrect for 1 frame.
			// (due to interpolator.remainingDistance being incorrect).
			//interpolator.MoveToCircleIntersection2D(position, pickNextWaypointDist);

            currentWaypoint = interpolator.segmentIndex;

			var distanceToEnd = remainingDistance;
			if (distanceToEnd <= endReachedDistance) 
            {
				reachedEndOfPath = true;
				OnTargetReached();
			}
		}

        public float remainingDistance 
        {
            get {
                return interpolator.valid ? interpolator.remainingDistance + ToPlane(interpolator.position - position).magnitude : float.PositiveInfinity;
            }
        }

        public virtual void OnTargetReached () 
        {
            character.OnTargetReached();
        }

        public void ClearPath()
        {
            interpolator.SetPath(null);
            path = null;
            reachedEndOfPath = false;
        }

        public void Init()
        {
            if (startHasRun)
            {
                Teleport(position, false);
            }
        }

        protected virtual void OnEnable () 
        {
            FindComponents();
            seeker.pathCallback += OnPathComplete;
            Init();
        }

        protected virtual void OnDisable () 
        {
            ClearPath();

            // Make sure we no longer receive callbacks when paths complete
            seeker.pathCallback -= OnPathComplete;

            //TODO
            //velocity2D = Vector3.zero;

            lastDeltaTime = 0;
        }

        public virtual void FindComponents () 
        {
            tr = transform;
            seeker = GetComponent<Seeker>();
            rvoController = GetComponent<RVOController>();
            // Find attached movement components
            rb = GetComponent<Rigidbody2D>();
            character = GetComponent<Character>();
        }

        public virtual void Teleport (Vector3 newPosition, bool clearPath = true) 
        {
            if (clearPath)
            {
                ClearPath();
            }

            // set values
            prevPosition1 = prevPosition2 = newPosition;
            tr.position = newPosition;

            if (rvoController != null && rvoController.enabled)
            {
                rvoController.Move(Vector3.zero);
            }
        }

        static NNConstraint cachedNNConstraint = NNConstraint.Default;
        protected Vector3 ClampToNavmesh (Vector3 position) 
        {
            if (constrainInsideGraph) 
            {
                cachedNNConstraint.tags = seeker.traversableTags;
                cachedNNConstraint.graphMask = seeker.graphMask;
                cachedNNConstraint.distanceXZ = true;
                var clampedPosition = AstarPath.active.GetNearest(position, cachedNNConstraint).position;

                // We cannot simply check for equality because some precision may be lost
                // if any coordinate transformations are used.
                var difference = ToPlane(clampedPosition - position);
                float sqrDifference = difference.sqrMagnitude;
                if (sqrDifference > 0.001f*0.001f) {
                    // The agent was outside the navmesh. Remove that component of the velocity
                    // so that the velocity only goes along the direction of the wall, not into it
                    //velocity2D -= difference * Vector2.Dot(difference, velocity2D) / sqrDifference; TODO

                    // Make sure the RVO system knows that there was a collision here
                    // Otherwise other agents may think this agent continued
                    // to move forwards and avoidance quality may suffer
                    if (rvoController != null && rvoController.enabled) 
                    {
                        rvoController.SetCollisionNormal(difference);
                    }
                    // Return the new position, but ignore any changes in the y coordinate from the ClampToNavmesh method as the y coordinates in the navmesh are rarely very accurate
                    return position + ToWorld(difference);
                }
            }

            return position;
        }

        public Vector3 position { get { return rb.position; } }

        public Vector3 velocity 
        {
            get 
            {
                return lastDeltaTime > 0.000001f ? (prevPosition1 - prevPosition2) / lastDeltaTime : Vector3.zero;
            }
        }

        public Vector3 steeringTarget 
        {
            get {
                return interpolator.valid ? interpolator.position : position;
            }
        }

        public bool pathPending 
        {
            get {
                return waitingForPathCalculation;
            }
        }

        Vector2 ToPlane(Vector3 point)
        {
            return new Vector2(point.x, point.y);
        }

        Vector3 ToWorld(Vector2 point)
        {
            return new Vector3(point.x, point.y);
        }
    }
}
