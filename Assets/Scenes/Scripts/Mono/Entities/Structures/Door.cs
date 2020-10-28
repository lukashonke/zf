using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Extensions;
using Assets.Scenes.Scripts.Mono.Building;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Util;
using Newtonsoft.Json;
using Pathfinding;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    /// <summary>
    /// door that can be opened by friendly entities
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class Door : Structure
    {
        [JsonProperty] public Vector3 openDirection;
        
        private float openStatus; // closed = 0, opened = 100
        private float openTarget;

        [JsonProperty]public bool opened = false;
        [JsonProperty]public bool targetOpened = true;
        [JsonProperty]public bool forceOpened = false;
        [JsonProperty]public float openSpeed = 1f;

        private bool isMoving = false;
        private Vector3 basePosition;

        public Door()
        {

        }

        public override void Awake()
        {
            base.Awake();

            //UpdatePathfinding();
        }

        public override void Start()
        {
            base.Start();

            var angles = this.transform.rotation.eulerAngles.z;

            openDirection = GetForwardVector(-90);
            this.basePosition = transform.position;

            UpdatePathfinding();
        }

        private int friendlyInside = 0;

        public override void OnTriggerEnter2D(Collider2D collider)
        {
            base.OnTriggerEnter2D(collider);

            var entity = collider.gameObject?.GetEntity();
            if (entity != null && IsFriendly(entity))
            {
                friendlyInside++;

                if (friendlyInside == 1)
                {
                    Open();
                }
            }
        }

        public override int GetCollisionDamage(float velocity)
        {
            return 0;
        }

        /*public override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);

            var entity = collider.gameObject?.GetEntity();
            if (entity != null && IsFriendly(entity))
            {
                friendlyInside--;

                if (friendlyInside <= 0)
                {
                    friendlyInside = 0;
                    //Close(); // TODO problem - collider se hejbe nahoru
                }
            }
        }*/

        public override void OnCollisionStay2D(Collision2D collision)
        {
            base.OnCollisionStay2D(collision);

            //isMoving = true;
        }

        public override void Update()
        {
            base.Update();

            if (isMoving)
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
                        StartCoroutine(CanCheckClose());
                    }
                }
            }
        }

        private IEnumerator CanCheckClose()
        {
            if (forceOpened)
                yield break;

            bool someoneInside = false;

            while (opened)
            {
                someoneInside = false;
                var friendlies = Physics2D.OverlapBoxAll(this.basePosition, this.transform.localScale, 0);

                foreach (Collider2D coll in friendlies)
                {
                    var entity = coll.gameObject?.GetEntity();
                    if (entity != null && IsFriendly(entity) && entity is Player)
                    {
                        someoneInside = true;
                        break;
                    }
                }

                if (someoneInside)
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

        private void UpdatePathfinding()
        {
            var update = new GraphUpdateObject(GetPathfindingBounds());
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
        }

        public override Bounds GetPathfindingBounds()
        {
            var xpos = this.basePosition;
            var bounds = new Bounds(xpos, new Vector3(this.transform.localScale.x, this.transform.localScale.y));

            return bounds;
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
            this.transform.position = basePosition + (openDirection * (openStatus));
        }

        public override IEnumerable<ContextAction> GetContextActions()
        {
            return base.GetContextActions().Union(
            new List<ContextAction>()
            {
                new ContextAction
                {
                    Label = "Open",
                    Action = (e) =>
                    {
                        Open();
                    },
                    IconPath = "Sprites/Icons/RotateLeft"
                },
                new ContextAction
                {
                    Label = "Close",
                    Action = (e) =>
                    {
                        Close();
                    },
                    IconPath = "Sprites/Icons/RotateRight"
                },
                new ContextAction
                {
                    Label = !forceOpened ? "Force open" : "Reset force open",
                    Action = (e) =>
                    {
                        forceOpened = !forceOpened;
                        Open();
                    },
                    IconPath = "Sprites/Icons/RotateRight"
                }
            });
        }
    }
}
