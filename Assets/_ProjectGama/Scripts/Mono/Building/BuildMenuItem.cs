using System;
using System.Collections.Generic;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;
using Assets._ProjectGama.Scripts.Common.Attributes;

namespace Assets._ProjectGama.Scripts.Mono.Building
{
    public class BuildMenuItem
    {
        /// <summary>
        /// Id of prefab built by this item
        /// </summary>
        public string id;

        /// <summary>The purchasable this item buys, set at runtime from content.</summary>
        [NonSerialized] public PurchasableDef purchasable;

        /// <summary>
        /// UI label
        /// </summary>
        public string label;

        /// <summary>
        /// what is built by this item
        /// </summary>
        public BuildEntity entity;

        /// <summary>
        /// how much it costs; set from Content/prices.json by BuildingSettings.LoadMenu
        /// </summary>
        [NonSerialized] public ItemCost[] priceItems;

        /// <summary>
        /// how much is received back when this item is built.. and then sold; set from Content/prices.json
        /// </summary>
        [NonSerialized] public ItemCost[] sellItems;

        /// <summary>
        /// how much this costs daily
        /// TODO this value is only displayed in UI, but not used in game
        /// </summary>
        public ItemCost[] priceDaily;

        /// <summary>
        /// what does this button do (build, destroy,..)
        /// </summary>
        [HideInInspector]public BuildAction action;

        /// <summary>
        /// drag n drop tool (single building, drawing line, drawing rectangle, drawing rectangle 'walls'
        /// </summary>
        public BuildTool tool;

        /// <summary>
        /// true if this can be built even if zombies are nearby the building position
        /// </summary>
        public bool ignoreBuildChecks;

        public bool ignoreNearbyMonstersChecks;

        /// <summary>
        /// the wall built first when this item is placed where there is no wall; written in content as the wall item's prefab id
        /// </summary>
        [JsonConverter(typeof(BuildMenuItemIdConverter))]
        public BuildMenuItem placeWallBelowItem;

        /// <summary>
        /// UI icon
        /// </summary>
        public Sprite icon;

        /// <summary>
        /// UI material
        /// </summary>
        public Material material;

        /// <summary>
        /// Tooltip text where the item is offered outside the build menu: a build order's action button (hiring at
        /// the Barracks) and the room wizard. The build menu tooltip shows the prefab's shortDescription from
        /// Content/texts.json instead, and this text only for a prefab without an entry there.
        /// </summary>
        public string description;

        /// <summary>
        /// func to retrieve UI description dynamically
        /// </summary>
        [NonSerialized] public Func<string> descriptionFunc;

        /// <summary>
        /// additional UI description
        /// </summary>
        public List<string> additionalDescription;

        public int freeUnits;

        /// <summary>
        /// 0 = no limit
        /// </summary>
        public int limitUnits;

        /// <summary>
        /// func to retrieve additional UI description dynamically
        /// </summary>
        [NonSerialized] public Func<List<string>> additionalDescriptionFunc;

        /// <summary>
        /// can only be built in one of these room types
        /// </summary>
        public List<RoomType> requiredRooms;

        /// <summary>
        /// entity will be spawned at soldier spawner
        /// </summary>
        public bool spawnAtWarriorPortal;

        public bool spawnAtWorkerPortal;

        public bool consumesPopulationLimit;

        /// <summary>
        /// can only be built on top of structures of the following types
        /// </summary>
        public List<Type> requiredStructures;

        /// <summary>Set from Content/prices.json by BuildingSettings.LoadMenu; 0 builds at once.</summary>
        [NonSerialized] public float buildDuration;

        public bool builtWithoutPosition;

        /// <summary>
        /// can only be built on empty ground (not on structure)
        /// </summary>
        public bool buildOnGround;

        [PrefabId] public List<string> upgrades;

        public int maxPerRoom;

        /// <summary>
        /// can only be built as attached to wall side (next to a wall)
        /// </summary>
        public bool buildOnWallSide;

        public CorsorType cursorType = CorsorType.Normal;

        public BuildMenuItem()
        {
            buildDisabled = false;
            isHighlighted = false;

            if (priceItems == null)
            {
                priceItems = new ItemCost[0];
            }

            if (priceDaily == null)
            {
                priceDaily = new ItemCost[0];
            }

            if (sellItems == null)
            {
                sellItems = new ItemCost[0];
            }
        }

        public void Init()
        {
            var child = this.go.transform.Find("Icon").GetComponent<Image>();

            if (previousBgMaterial == null)
            {
                previousIconMaterial = child.material;
            }

            if (previousBgMaterial == null)
            {
                previousBgMaterial = this.go.GetComponent<Image>().material;
            }
        }

        public float GetBuildDuration()
        {
            if (Constants.InstantBuild)
            {
                return 0.5f;
            }

            return buildDuration;
        }

        private GameObject go;
        private bool buildDisabled = false;
        private bool isHighlighted = false;
        private Material previousBgMaterial;
        private Material previousIconMaterial;

        public void SetGameObject(GameObject go)
        {
            this.go = go;
        }

        /// <summary>The item's button in the build menu, or null before the map editor built the menu.</summary>
        public GameObject GetGameObject() => go;

        public void SetHighlighted(bool b)
        {
            if (b != isHighlighted)
            {
                this.isHighlighted = b;

                this.go.transform.Find("Highlight").gameObject.GetComponent<Image>().enabled = isHighlighted;
            }
        }

        public void SetBuildLocked(bool b)
        {
            if (go == null) return;
            
            this.go.transform.Find("Lock").gameObject.SetActive(b);
        }

        public void SetBuildDisabled(bool b)
        {
            if (go == null) return;
            
            //if (b != buildDisabled)
            {
                this.buildDisabled = b;

                var child = this.go.transform.Find("Icon").GetComponent<Image>();

                if (!buildDisabled)
                {
                    this.go.GetComponent<Button>().enabled = true;

                    if (previousBgMaterial != null)
                    {
                        this.go.GetComponent<Image>().material = previousBgMaterial;
                    }

                    if (previousIconMaterial != null)
                    {
                        child.material = previousIconMaterial;
                    }
                }
                else
                {
                    //previousIconMaterial = child.material;
                    //previousBgMaterial = this.go.GetComponent<Image>().material;

                    this.go.GetComponent<Button>().enabled = false;

                    child.material = Gamesystem.References.unbuildableMenuItemMaterial;
                    this.go.GetComponent<Image>().material = Gamesystem.References.unbuildableMenuItemBgMaterial;
                }
            }
        }
    }
}
