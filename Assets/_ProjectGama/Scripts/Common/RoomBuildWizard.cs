using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Assets._ProjectGama.Scripts.Common
{
    public class RoomBuildWizard
    {
        public RoomBuildWizard(GameObject buildWizard)
        {
            this.buildWizard = buildWizard;

            icon = buildWizard.transform.Find("Icon").GetComponent<Image>();
            title = buildWizard.transform.Find("Title").GetComponent<TextMeshProUGUI>();
            description = buildWizard.transform.Find("RoomDescription").GetComponent<TextMeshProUGUI>();
            confirmButton = buildWizard.transform.Find("ConfirmButton").GetComponent<Button>();
            costsGo = buildWizard.transform.Find("Costs").gameObject;
            costTemplate = costsGo.transform.Find("CostTemplate").gameObject;

            costTemplate.SetActive(false);
        }

        public GameObject buildWizard;

        public BuildMenuItem originalMenuItem;

        public Room buildingRoom;

        public Dictionary<ConstructionEntity, BuildMenuItem> constructionEntities = new Dictionary<ConstructionEntity, BuildMenuItem>();

        public List<Vector3Int> roomTiles = new List<Vector3Int>();

        public Dictionary<GameResource, ItemCost> costs;

        private Image icon;
        private TextMeshProUGUI title;
        private TextMeshProUGUI description;
        private Button confirmButton;

        private GameObject costsGo;
        private GameObject costTemplate;

        public void UpdateUI()
        {
            if (originalMenuItem != null)
            {
                title.text = $"Building {originalMenuItem.label}";
                description.text = originalMenuItem.description;
            }
            else
            {
                title.text = "Building";
                description.text = "";
            }

            //confirmButton.interactable = CanConfirm();

            foreach (Transform child in costsGo.transform)
            {
                if (child.gameObject != costTemplate)
                {
                    Object.Destroy(child.gameObject);
                }
            }

            foreach (var kp in costs)
            {
                var costItem = Object.Instantiate(costTemplate);
                var costIcon = costItem.transform.Find("Icon").GetComponent<Image>();
                var costAmmount = costItem.transform.Find("Ammount").GetComponent<TextMeshProUGUI>();

                costIcon.sprite = Utils.GetResourceIcon(kp.Key);
                costAmmount.text = kp.Value.ammount.ToString();

                costItem.SetActive(true);
            }
        }

        public void SetRoom(Room room)
        {
            this.buildingRoom = room;

            buildingRoom.SetIsBeingBuiltInWizard(true);

            UpdateCosts();
        }

        public void AddConstructionEntity(ConstructionEntity entity, BuildMenuItem item)
        {
            constructionEntities.Add(entity, item);

            UpdateCosts();
        }

        public void RemoveConstructionEntity(ConstructionEntity structure)
        {
            constructionEntities.Remove(structure);

            UpdateCosts();
        }

        public void AddRoomTile(Vector3Int tile)
        {
            if (roomTiles.Contains(tile)) return;

            roomTiles.Add(tile);
        }

        public bool RemoveRoomTile(Vector3Int tile)
        {
            return roomTiles.Remove(tile);
        }

        private Dictionary<GameResource, ItemCost> UpdateCosts()
        {
            costs = new Dictionary<GameResource, ItemCost>();

            foreach (var kp in constructionEntities)
            {
                foreach (ItemCost cost in kp.Key.priceItems)
                {
                    if (!costs.ContainsKey(cost.resource))
                    {
                        costs.Add(cost.resource, new ItemCost(cost.resource, cost.ammount));
                    }
                    else
                    {
                        costs[cost.resource].ammount += cost.ammount;
                    }
                }
            }

            UpdateUI();

            return costs;
        }

        public bool CanBuy()
        {
            return true;

            if (Gamesystem.Instance.MapEditor.noCostMode) return true;

            bool canBuyAll = true;
            foreach (KeyValuePair<GameResource, ItemCost> kp in costs)
            {
                if (!Gamesystem.Instance.MapEditor.CanBuy(kp.Value.ammount, kp.Value.resource))
                {
                    canBuyAll = false;
                    break;
                }
            }

            return canBuyAll;
        }

        public bool CanConfirm()
        {
            return CanBuy() && (buildingRoom == null || buildingRoom.CanFunction(true, true));
        }

        public bool Confirm()
        {
            UpdateCosts();

            //TODO cEntity might not have been initialized - theres fixed update delay
            if (CanConfirm())
            {
                if (buildingRoom != null)
                {
                    buildingRoom.SetIsBeingBuiltInWizard(false);
                }
                /*var costs = UpdateCosts();
                foreach (var kp in costs)
                {
                    Gamesystem.Instance.MapEditor.Buy(kp.Value.ammount, kp.Value.resource);
                }*/

                return true;
            }

            return false;
        }

        public void Abort()
        {
            foreach (var kp in constructionEntities)
            {
                kp.Key.Abort(refund: true);
            }

            Gamesystem.Instance.MapEditor.UnsetRoomAtTiles(roomTiles.ToArray());
        }
    }
}
