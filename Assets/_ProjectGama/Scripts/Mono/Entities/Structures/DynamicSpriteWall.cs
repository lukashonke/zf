using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Scriptable;
using Assets._ProjectGama.Scripts.Util;
using FunkyCode;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class DynamicSpriteWall : Wall
    {
        public Dictionary<StructureSpriteType, Sprite> sprite = new Dictionary<StructureSpriteType, Sprite>();

        public Dictionary<StructureSpriteType, Sprite> shadowSprite = new Dictionary<StructureSpriteType, Sprite>();

        // Odin migration twin: holds a native copy of the Odin field above until Odin is removed.
        [HideInInspector] public SerializableDictionary<StructureSpriteType, Sprite> spriteNative = new SerializableDictionary<StructureSpriteType, Sprite>();
        [HideInInspector] public SerializableDictionary<StructureSpriteType, Sprite> shadowSpriteNative = new SerializableDictionary<StructureSpriteType, Sprite>();

        public Vector3 originalPosition;
        [NonSerialized] private bool originalPositionSet;

        public override void Start()
        {
            base.Start();

            this.originalPosition = this.transform.position;

            originalPositionSet = true;

            UpdateCurrentSprite();
        }

        public override void AddChildObject(Entity obj)
        {
            base.AddChildObject(obj);
            
            UpdateCurrentSprite();
        }

        public override void RemoveChildObject(Entity obj)
        {
            base.RemoveChildObject(obj);
            
            UpdateCurrentSprite();
        }

        public void UpdateCurrentSprite()
        {
            if (!originalPositionSet) return; // not yet initialized
            
            var renderer = GetComponent<SpriteRenderer>();

            var shadow = gameObject.transform.parent.Find("Shadow");
            var shadowRenderer = shadow.GetComponent<SpriteRenderer>();

            var spriteType = GetCurrentSprite(out var rotation, out var move);

            renderer.sprite = sprite[spriteType];
            shadowRenderer.sprite = shadowSprite[spriteType];

            if (rotation != null)
            {
                this.transform.rotation = Quaternion.Euler(0, 0, rotation.Value);
                //shadow.transform.rotation = this.transform.rotation;
            }
            
            this.transform.position = originalPosition + move;
            shadow.transform.localPosition = Vector3.zero;
            //shadow.transform.position = this.transform.position + Gamesystem.Instance.visualSettings.shadowPosition[ShadowType.Wall];

            //Vector2 size = renderer.sprite.bounds.size;
            //collider.size = size;
            //collider.offset = renderer.sprite.bounds.center;

            var lightCollider = GetComponent<LightCollider2D>();
            if (lightCollider != null)
            {
                lightCollider.Initialize();
            }
        }

        /*public override Bounds GetBoundsBox()
        {
            var renderer = GetComponent<SpriteRenderer>();

            return new Bounds(renderer.sprite.bounds.center, renderer.sprite.bounds.size + new Vector3(.125f, .125f, 0));
        }*/

        public StructureSpriteType GetCurrentSprite(out float? rotation, out Vector3 move)
        {
            if (childObjects != null && childObjects.Any())
            {
                rotation = 0;
                move = Vector3.zero;
                return StructureSpriteType.TrapOnTop;
            }
            
            var tilemap = Gamesystem.Instance.StructuresTilemap;
            var tilePosition = tilemap.WorldToCell(GetPosition());

            bool hasLeft = IsNeighbourWallAt(new Vector3Int(tilePosition.x - 1, tilePosition.y, tilePosition.z));
            bool hasRight = IsNeighbourWallAt(new Vector3Int(tilePosition.x + 1, tilePosition.y, tilePosition.z));
            bool hasUp = IsNeighbourWallAt(new Vector3Int(tilePosition.x, tilePosition.y + 1, tilePosition.z));
            bool hasDown = IsNeighbourWallAt(new Vector3Int(tilePosition.x, tilePosition.y - 1, tilePosition.z));

            bool horizontal = hasRight && hasLeft;
            bool vertical = hasUp && hasDown;

            var center = originalPosition;

            if (horizontal && vertical) // 4 sides
            {
                rotation = 0;
                move = Vector3.zero;
                return StructureSpriteType.FourSection;
            }

            if (horizontal) // 2-3 sides
            {
                if (hasUp)
                {
                    rotation = 0;
                    move = new Vector3(0, .125f, 0);
                    return StructureSpriteType.ThreeSectionU;
                }
                else if (hasDown)
                {
                    rotation = 0;
                    move = new Vector3(0, -.125f, 0);
                    return StructureSpriteType.ThreeSectionD;
                }
                else
                {
                    rotation = 0;
                    move = Vector3.zero;
                    return StructureSpriteType.LineHorizontal;
                }
            }

            if (vertical) // 2-3 sides
            {
                if (hasRight)
                {
                    rotation = 0;
                    move = new Vector3(0.125f, 0, 0);

                    return StructureSpriteType.ThreeSectionR;
                }
                else if (hasLeft)
                {
                    rotation = 0;
                    move = new Vector3(-0.125f, 0, 0);
                    return StructureSpriteType.ThreeSectionL;
                }
                else
                {
                    rotation = 0;
                    move = Vector3.zero;
                    return StructureSpriteType.LineVertical;
                }
            }

            if (!hasLeft && !hasRight && !hasUp && !hasDown)
            {
                rotation = null;
                move = Vector3.zero;
                return StructureSpriteType.LineHorizontal;
            }

            if (hasLeft && hasDown)
            {
                rotation = 0;
                move = new Vector3(-0.125f, -0.125f, 0);
                return StructureSpriteType.TurnLD;
            }

            if (hasLeft && hasUp)
            {
                rotation = 0;
                move = new Vector3(-0.125f, 0.125f, 0);
                return StructureSpriteType.TurnLU;
            }

            if (hasRight && hasDown)
            {
                rotation = 0;
                move = new Vector3(0.125f, -0.125f, 0);
                return StructureSpriteType.TurnRD;
            }

            if (hasRight && hasUp)
            {
                rotation = 0;
                move = new Vector3(0.125f, 0.125f, 0);
                return StructureSpriteType.TurnRU;
            }

            if (hasLeft)
            {
                rotation = 0;
                move = Vector3.zero;
                return StructureSpriteType.LineHorizontal;
            }

            if (hasRight)
            {
                rotation = 0;
                move = Vector3.zero;

                return StructureSpriteType.LineHorizontal;
            }

            if (hasUp)
            {
                rotation = 0;
                move = Vector3.zero;
                return StructureSpriteType.LineVertical;
            }

            if (hasDown)
            {
                rotation = 0;
                move = Vector3.zero;
                return StructureSpriteType.LineVertical;
            }
            
            rotation = null;
            move = Vector3.zero;

            return StructureSpriteType.LineHorizontal;
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            if (this.transform.parent != null)
            {
                Destroy(this.transform.parent.gameObject);
            }
        }
    }
}
