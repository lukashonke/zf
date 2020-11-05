using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Interfaces;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Obsolete
{
    [Obsolete("use TrapTrigger instead")]
    public class TriggerParent : MonoBehaviour
    {
        public int tilesForward = 1;

        protected ITriggerable triggerable;

        public void Awake()
        {
            if (triggerable == null)
            {
                triggerable = GetComponentInParent<ITriggerable>();
            }
        }

        public void Start()
        {
            RefreshScale();

            Invoke("RefreshScale", .5f);
        }

        public void RefreshScale()
        {
            if (triggerable == null || triggerable.IsPlaceholder()) return;

            var heading = Utils.GetHeading(triggerable.GetTransform());

            var tilemaps = new Tilemap[]
            {
                Gamesystem.Instance.StructuresTilemap, 
                Gamesystem.Instance.TerrainTilemap,
                //Gamesystem.Instance.TrapsTilemap
            };

            var list = new List<int>();

            foreach (var tilemap in tilemaps)
            {
                var currentPos = tilemap.WorldToCell(triggerable.GetPosition());
                var firstStructure = TilemapUtils.FirstTileInDirection(triggerable.GetPosition(), TilemapUtils.Cast(heading), tilemap, out var tiles);

                if (firstStructure.HasValue)
                {
                    list.Add((int) ((currentPos - firstStructure.Value).magnitude) - 1);
                }
            }

            if (!list.Any())
            {
                this.tilesForward = 0;
            }
            else
            {
                this.tilesForward = list.Min();
            }

            SetScale(this.tilesForward);
        }

        public void SetScale(int tilesForward)
        {
            this.tilesForward = tilesForward;

            if (tilesForward == 0)
            {
                this.enabled = false;
            }
            else
            {
                this.enabled = true;
            }

            // tiles 1 -> y = 1
            // tiles 2 -> y = 1.5
            // tiles 3 -> y = 2
            // tiles 4 => y = 2.5

            var posY = (float) (1 + ((tilesForward - 1) * 0.5));

            var heading = Utils.GetHeading(this.transform);

            this.transform.localScale = new Vector3(this.transform.localScale.x, tilesForward, this.transform.localScale.z);
            this.transform.localPosition = new Vector3(this.transform.localPosition.x, posY, this.transform.localPosition.z);
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            triggerable.OnCollisionEnter2D(collision);
        }

        void OnCollisionExit2D(Collision2D collision)
        {
            triggerable.OnCollisionExit2D(collision);
        }

        void OnCollisionStay2D(Collision2D collision)
        {
            triggerable.OnCollisionStay2D(collision);
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            triggerable.OnTriggerEnter2D(collision);
        }

        void OnTriggerExit2D(Collider2D collision)
        {
            triggerable.OnTriggerExit2D(collision);
        }

        void OnTriggerStay2D(Collider2D collision)
        {
            triggerable.OnTriggerStay2D(collision);
        }
    }
}
