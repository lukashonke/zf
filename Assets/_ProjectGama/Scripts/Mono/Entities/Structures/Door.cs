using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Actions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    /// <summary>
    /// door that can be opened by friendly entities
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class Door : Structure
    {
        [JsonProperty][FoldoutGroup("Door")][Tooltip("Direction that point where this door moves when it slides open")]
        public Vector3 openDirection;
        
        [JsonProperty][FoldoutGroup("Door")][Tooltip("True if door are opened")]
        public bool opened = false;
        [JsonProperty][FoldoutGroup("Door")][Tooltip("if true, door is supposed to be opened (it might be opened or it might be opening atm). If false, door is supposed to be closed.")]
        public bool targetOpened = true;
        [JsonProperty][FoldoutGroup("Door")][Tooltip("force door to be always open")]
        public bool forceOpened = false;
        [JsonProperty][FoldoutGroup("Door")][Tooltip("how long does it take to open or close the door")]
        public float openSpeed = 1f;

        private float openStatus; // closed = 0, opened = 100
        private float openTarget;
        private bool isMoving = false;
        private Vector3 basePosition;

        private Collider2D doorAreaCollider;

        private int friendlyInside = 0;
        private int enemiesInside = 0;

        private bool lastOpenWasPlayersOrder = false;
        private float nextTimeDoorCanChange = 0;
        private float doorTimeUntilChangeAfterPlayersOrder = 1f;

        public Door()
        {

        }

        public override void Awake()
        {
            base.Awake();

            basePosition = transform.parent.localPosition;
            doorAreaCollider = transform.parent.gameObject.GetComponent<Collider2D>();

            //UpdatePathfinding();
        }

        public override void Start()
        {
            base.Start();

            openDirection = GetForwardVector(-90);

            UpdatePathfindingGraph(GetPathfindingBounds(), false);
        }

        public override Vector3 GetPosition()
        {
            if (this.transform.parent == null) return this.transform.position;
            return this.transform.parent.position;
        }

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            var entity = collider.gameObject?.GetCharacter();
            if (entity != null)
            {
                if (IsFriendly(entity))
                {
                    friendlyInside++;
                }
                else
                {
                    enemiesInside++;
                }

                if (friendlyInside > 0 && enemiesInside == 0)
                {
                    Open();
                }
            }
        }

        public override void OnTriggerExit2D(Collider2D collider)
        {
            base.OnTriggerExit2D(collider);

            var entity = collider.gameObject?.GetEntity();
            if (entity != null && IsFriendly(entity))
            {
                if (IsFriendly(entity))
                {
                    friendlyInside--;
                }
                else
                {
                    enemiesInside--;
                }

                if (friendlyInside <= 0) friendlyInside = 0;
                if (enemiesInside <= 0) enemiesInside = 0;
            }
        }

        public override int GetCollisionDamage(Entity collidedWith, float velocity)
        {
            return 0;
        }

        public override void OnCollisionStay2D(Collision2D collision)
        {
            base.OnCollisionStay2D(collision);

            //isMoving = true;
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            if (this.transform.parent != null)
            {
                Destroy(this.transform.parent.gameObject);
            }
        }

        public override void OnPlayerDoubleClick()
        {
            base.OnPlayerDoubleClick();

            Open();
            lastOpenWasPlayersOrder = true;
        }

        public override void DoUpdate()
        {
            base.DoUpdate();

            if (isMoving && Time.time > nextTimeDoorCanChange && isAlive)
            {
                if (targetOpened && openStatus < openTarget)
                {
                    openStatus += Time.deltaTime * openSpeed;

                    UpdatePosition();
                }
                else if (!targetOpened && openStatus > openTarget)
                {
                    openStatus -= Time.deltaTime * openSpeed;

                    UpdatePosition();
                }
                else
                {
                    openTarget = 0;
                    isMoving = false;
                    opened = targetOpened;

                    UpdatePathfinding();

                    if (opened)
                    {
                        if (lastOpenWasPlayersOrder)
                        {
                            nextTimeDoorCanChange = Time.time + doorTimeUntilChangeAfterPlayersOrder;
                        }

                        StartCoroutine(CanCheckClose());
                    }

                    lastOpenWasPlayersOrder = false;
                }
            }
        }

        private IEnumerator CanCheckClose()
        {
            if (forceOpened)
                yield break;

            bool friendlyInside;
            bool enemyInside;

            while (opened)
            {
                friendlyInside = false;
                enemyInside = false;
                var objectsInDoorArea = Physics2D.OverlapBoxAll(this.basePosition, this.transform.localScale, 0);

                foreach (Collider2D coll in objectsInDoorArea)
                {
                    var entity = coll.gameObject?.GetEntity();
                    if (entity != null)
                    {
                        if (IsFriendly(entity) && entity is Player)
                        {
                            friendlyInside = true;
                        }
                        else if (entity is Zombie zombie && !IsFriendly(zombie))
                        {
                            enemyInside = true;
                            break; // single enemy inside is enough to close the door
                        }
                    }
                }

                if (friendlyInside && !enemyInside)
                {
                    yield return new WaitForSeconds(0.2f);
                }
                else
                {
                    Close();
                    break;
                }
            }
        }

        //GraphUpdateObject update;
        public override void DrawShapes(Camera camera)
        {
            base.DrawShapes(camera);

            if (drawingDebugInfo)
            {
                /*if (update != null)
                {
                    if (update.changedNodes != null)
                    {
                        foreach (var node in update.changedNodes)
                        {

                        }
                    }

                    return;
                }

                update = new GraphUpdateObject(GetPathfindingBounds());

                update.trackChangedNodes = true;

                if (opened)
                {
                    update.modifyTag = true;
                    update.setTag = 0;
                }
                else
                {
                    update.modifyTag = true;
                    update.setTag = 1;
                }

                AstarPath.active.UpdateGraphs(update, Single.MinValue);

                AstarPath.active.FlushGraphUpdates();*/
            }
        }

        public override void UpdatePathfindingGraph(Bounds bounds, bool destroying)
        {
            if (destroying)
            {
                Utils.UpdatePathfindingGraph(GetPathfindingBounds(), (node) => node.Tag = 0);       
            }
            else
            {
                Utils.UpdatePathfindingGraph(GetPathfindingBounds(), (node) => node.Tag = (uint) (opened ? 0 : 1));    
            }
        }

        private void UpdatePathfinding()
        {
            Utils.UpdatePathfindingGraph(GetPathfindingBounds(), (node) => node.Tag = (uint) (opened ? 0 : 1));
            
            
            /*var update = new GraphUpdateObject(GetPathfindingBounds());
            if (opened)
            {
                update.modifyTag = true;
                update.setTag = 0;
            }
            else
            {
                update.modifyTag = true;
                update.setTag = 1;
            }*/

            //AstarPath.active.UpdateGraphs(update, Single.MinValue);
            
            /*var nearest = AstarPath.active.GetNearest(GetPosition()).node as GridNode;
            var grid = nearest.Graph as GridGraph;

            var node = grid.GetNode(nearest.XCoordinateInGrid - 1, nearest.ZCoordinateInGrid);
            if (node != null)
            {
                if (node.Tag == 0)
                {
                    node.Tag = 6;
                }
            }*/
        }

        public override Bounds GetPathfindingBounds()
        {
            return doorAreaCollider.bounds;
            /*var xpos = this.basePosition;
            var bounds = new Bounds(xpos, new Vector3(this.transform.localScale.x, this.transform.localScale.y));

            return bounds;*/
        }

        public void Open()
        {
            if (isMoving) return;

            isMoving = true;
            openTarget = 1;
            targetOpened = true;
        }

        public void Close()
        {
            if (isMoving) return;

            isMoving = true;
            openTarget = 0;
            targetOpened = false;
        }

        private void UpdatePosition()
        {
            bool doorEnabled = !(openStatus > 0);

            physicsCollider.enabled = doorEnabled;

            this.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(90, 0, openStatus));
            //this.transform.position = basePosition + (openDirection * (openStatus));
        }

        public override string GetUiStatsDescription()
        {
            StringBuilder sb = new StringBuilder();

            //TODO
            //sb.AppendLine($"Status: {stat}");

            return sb.ToString();
        }

        public override bool AllowRoomOnTiles()
        {
            return false;
        }

        public override IEnumerable<ContextAction> GetContextMenuActions()
        {
            return base.GetContextMenuActions().Union(
            new List<ContextAction>()
            {
                new ContextAction
                {
                    Label = "Open",
                    Action = (e) =>
                    {
                        Open();
                        lastOpenWasPlayersOrder = true;
                    },
                    Icon = Gamesystem.References.openIcon
                },
                new ContextAction
                {
                    Label = "Close",
                    Action = (e) =>
                    {
                        Close();
                        lastOpenWasPlayersOrder = true;
                    },
                    Icon = Gamesystem.References.closeIcon
                },
                new ContextAction
                {
                    Label = !forceOpened ? "Force open" : "Reset",
                    Action = (e) =>
                    {
                        forceOpened = !forceOpened;
                        Open();
                    },
                    Icon = Gamesystem.References.autoOpenIcon
                }
            });
        }
    }
}
