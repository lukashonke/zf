using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Content;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Scriptable.Upgrade;
using Assets._ProjectGama.Scripts.Util;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets._ProjectGama.Scripts.Mono.UI
{
    public class ResearchItem : MonoBehaviour
    {
        /// <summary>Id of the researched upgrade in Content/purchasables.</summary>
        public string itemId;

        private UpgradeDef Item => ContentDatabase.Get<UpgradeDef>(itemId);
        
        public List<ItemCost> buyCosts;

        public float researchDuration;

        [OnValueChanged("UpdateOriginalColor")]
        public Color originalColor;

        [Button("Update Visual")]
        public void UpdateVisual()
        {
            foreach (Transform child in this.transform)
            {
                if (child.name == "Title")
                {
                    child.gameObject.GetComponent<TextMeshProUGUI>().text = Item.name;
                }
                else if (child.name == "ShortDescription")
                {
                    child.gameObject.GetComponent<TextMeshProUGUI>().text = Item.shortDescription;
                }
                else if (child.name == "Icon")
                {
                    child.gameObject.GetComponent<Image>().sprite = Item.icon;
                }
                else if (child.name == "Tooltip")
                {
                    child.gameObject.transform.Find("TooltipDescription").GetComponent<TextMeshProUGUI>().text = Item.longDescription;
                }
            }
        }

        private void UpdateOriginalColor()
        {
            SetColor(originalColor);
        }

        private void SetColor(Color c)
        {
            foreach (var componentInChild in gameObject.GetComponentsInChildren<Image>())
            {
                if (componentInChild.gameObject.name.Contains("ResearchItem")
                    || componentInChild.gameObject.name == "Border"
                    || componentInChild.gameObject.name == "Progress")
                {
                    componentInChild.color = c;
                }
            }
        }

        private GameObject progress;
        private GameObject tooltip;
        private Button button;
        private RectTransform progressRect;
        private float progressRectWidth;

        private Sprite originalIcon;
        private Image icon;
        
        private float researchProgress;

        public void Initialize()
        {
            var button = gameObject.GetComponent<Button>();
            this.button = button;
            
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnClick);
            progress = this.gameObject.transform.Find("Progress").gameObject;
            progressRect = progress.GetComponent<RectTransform>();
            progressRectWidth = progressRect.sizeDelta.x;
            
            tooltip = this.gameObject.transform.Find("Tooltip").gameObject;
            tooltip.SetActive(false);
            tooltip.transform.SetParent(this.transform.parent);
            tooltip.transform.SetAsLastSibling();

            icon = this.gameObject.transform.Find("Icon").gameObject.GetComponent<Image>();
            originalIcon = icon.sprite;
            
            progress.SetActive(false);
            
            var trigger = gameObject.GetComponent<EventTrigger>();

            EventTrigger.Entry entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerEnter;
            entry.callback.AddListener( (eventData) => { OnHoverEnter(); } );
            trigger.triggers.Add(entry);

            entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerExit;
            entry.callback.AddListener( (eventData) => { OnHoverExit(); } );
            trigger.triggers.Add(entry);

            if (buyCosts != null)
            {
                var panel = this.gameObject.transform.Find("ResearchItem_CostPanel");

                var prefab = panel.transform.Find("CostItem");

                foreach (var costs in buyCosts)
                {
                    var item = Instantiate(prefab, panel);
                    item.transform.Find("Icon").GetComponent<Image>().sprite = costs.resource.GetResourceIcon();
                    item.transform.Find("Ammount").GetComponent<TextMeshProUGUI>().text = $"{costs.ammount}";
                }
                
                prefab.gameObject.SetActive(false);
            }

            researchProgress = 0;
        }

        public void OnHoverEnter()
        {
            tooltip.SetActive(true);
        }

        public void OnHoverExit()
        {
            tooltip.SetActive(false);
        }

        public void UpdateVisuals()
        {
            if (Gamestatus.Instance.IsGlobalUpgradeResearched(Item))
            {
                SetFinished();
            }
            else
            {
                bool canBePurchased = true;
                
                if (Item.requiresPurchased != null && Item.requiresPurchased.Any())
                {
                    if (Item.requiresPurchased.Any(u => !Gamestatus.Instance.HasAppliedUpgradeId(u)))
                    {
                        canBePurchased = false;
                    }
                }
                            
                if (Item.requiresUnlocked != null && Item.requiresUnlocked.Any())
                {
                    if (Item.requiresUnlocked.Any(u => Gamestatus.Instance.IsLocked(u)))
                    {
                        canBePurchased = false;
                    }
                }
                
                if (Item.requiresBuiltBuildings != null && Item.requiresBuiltBuildings.Any())
                {
                    foreach (PrefabIds prefabIds in Item.requiresBuiltBuildings)
                    {
                        var entities = GameobjectHolder.Instance.GetEntitiesByPrefabId(prefabIds);
                        if (entities == null || !entities.Any() || entities.All(e => e == null || !e.isAlive))
                        {
                            canBePurchased = false;
                            break;
                        }    
                    }
                }

                if (!canBePurchased)
                {
                    SetLocked();
                }
                else
                {
                    SetCanBePurchased();
                }
            }
        }

        private void SetLocked()
        {
            button.interactable = false;
            progress.SetActive(false);
            SetColor(Gamesystem.Instance.visualSettings.researchLockedColor);
            icon.sprite = originalIcon;
            icon.color = Color.gray;
        }

        private void SetCanBePurchased()
        {
            button.interactable = true;
            SetColor(originalColor);
            icon.sprite = originalIcon;
            icon.color = Color.white;
        }

        private void SetFinished()
        {
            button.interactable = false;
            SetColor(Gamesystem.Instance.visualSettings.researchPurchasedColor);
            icon.sprite = originalIcon;
            icon.color = Color.white;
        }

        private void SetBeingResearched()
        {
            SetColor(Gamesystem.Instance.visualSettings.researchInProgressColor);
            icon.sprite = originalIcon;
            icon.color = Color.white;
        }
        
        public void StartResearch()
        {
            if (!Gamesystem.Instance.MapEditor.researchManager.CanStillResearch())
            {
                return;
            }

            if (!CanBuy())
            {
                return;
            }

            if (!(researchProgress > 0) && !Gamesystem.Instance.MapEditor.noCostMode)
            {
                if (buyCosts != null)
                {
                    foreach (ItemCost cost in buyCosts)
                    {
                        Gamesystem.Instance.Status.Pay(cost.ammount, false, cost.resource);
                    }
                }
            }

            SetBeingResearched();
            
            progress.SetActive(true);
            progressRect.sizeDelta = new Vector2(researchProgress / researchDuration * progressRectWidth, progressRect.sizeDelta.y);
            
            Gamesystem.Instance.MapEditor.researchManager.StartResearch(this);
        }

        private bool CanBuy()
        {
            if (Gamestatus.Instance.IsGlobalUpgradeResearched(Item)) return false;
            
            if (researchProgress > 0) return true;

            if (buyCosts == null) return true;
            
            if (Gamesystem.Instance.MapEditor.noCostMode) return true;

            foreach (ItemCost cost in buyCosts)
            {
                if (!Gamesystem.Instance.Status.HasResource(cost.ammount, cost.resource))
                {
                    return false;
                }
            }

            return true;
        }

        public void PauseResearch()
        {
            Gamesystem.Instance.MapEditor.researchManager.StopResearch(this);
        }

        public void FinishResearch()
        {
            Gamesystem.Instance.MapEditor.researchManager.FinishResearch(this);
            
            if (Item.canBuyOnlyOneGlobally)
            {
                if (!Gamestatus.Instance.CanAddGlobalUpgrade(Item))
                {
                    // weird
                    return;
                }
                    
                Gamestatus.Instance.AddGlobalUpgrade(Item, true, null);
            }
                
            Gamestatus.Instance.ApplyUpgradeId(Item);

            Item.Apply(null);
            
            Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info,
                Guid.NewGuid().ToString().GetHashCode(), $"Research complete!", $"{Item.name} has been researched.",
                60f, Item.icon, closable: true);
            
            Gamesystem.Instance.MapEditor.researchManager.UpdateAllVisuals();
            
            Gamesystem.Instance.GameobjectSelector.RedrawSelection();
        }

        private void OnClick()
        {
            if (Gamesystem.Instance.MapEditor.researchManager.activeItems.Contains(this))
            {
                PauseResearch();   
            }
            else if(CanBuy())
            {
                StartResearch();
            }
        }

        private float nextUpdateAt;

        public void UpdateProgress()
        {
            if (Constants.InstantBuild) researchProgress = researchDuration;
            
            researchProgress += Time.deltaTime;
                
            if (researchProgress >= researchDuration)
            {
                FinishResearch();
                researchProgress = researchDuration;
            }

            if (nextUpdateAt < Time.time)
            {
                nextUpdateAt = Time.time + 0.1f;
                progressRect.sizeDelta = new Vector2(researchProgress / researchDuration * progressRectWidth, progressRect.sizeDelta.y);
            }
        }
    }
}