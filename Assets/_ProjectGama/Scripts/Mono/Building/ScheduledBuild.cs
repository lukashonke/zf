using System;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.MapEditors;
using Assets._ProjectGama.Scripts.Util;
using TMPro;
using UnityEngine;
using Object = System.Object;

namespace Assets._ProjectGama.Scripts.Mono.Building
{
    public class ScheduledBuild
    {
        private int buildId;

        public ScheduledBuild()
        {
            buildId = Guid.NewGuid().ToString().GetHashCode();
            inProgress = false;
        }

        public ScheduledBuildType buildType;

        public ICanQueueBuild owner; 
        
        public GameObject progressDisplayGo;
        public TextMeshProUGUI progressDisplayText;

        public BuildMenuItem menuItem;

        public bool inProgress;

        public float buildStart;
        public float buildEnd;

        private float updateInterval = .5f;
        private float nextUpdate;

        public bool aborted = false;

        public void OnUpdateInProgress()
        {
            if (Time.time > nextUpdate)
            {
                nextUpdate = Time.time + updateInterval;

                Sprite icon = Gamesystem.Instance.visualSettings.GetPrefabIcon(menuItem.id);
                if (icon == null) icon = Gamesystem.Instance.references.genericIcon;

                int seconds = (int) Math.Round((buildEnd - Time.time));

                if (inProgress)
                {
                    if (progressDisplayText != null)
                    {
                        progressDisplayText.text = seconds + "s";
                    }

                    if (owner.BuildQueueDisplayNotifications())
                    {
                        Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Build, buildId, $"Building {menuItem.label}", "Building, remaining time: " + seconds, float.MaxValue, icon, true, Abort);
                    }
                }
                else
                {
                    if (progressDisplayText != null)
                    {
                        progressDisplayText.text = "";
                    }

                    if (owner.BuildQueueDisplayNotifications())
                    {
                        Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Build, buildId, $"Building {menuItem.label}", "In queue", float.MaxValue, icon, true, Abort);
                    }
                }

            }

            if (inProgress && buildEnd < Time.time)
            {
                Finish();
            }
        }

        public void Finish()
        {
            if (aborted) return;

            if (!owner.Spawn(buildType, menuItem))
            {
                Abort();
            }

            if (owner.BuildQueueDisplayNotifications())
            {
                Gamesystem.Instance.NotificationSystem.RemoveNotification(buildId);
            }
            
            if (progressDisplayGo != null)
            {
                GameObject.Destroy(progressDisplayGo);
                progressDisplayGo = null;
            }

            aborted = true;

            owner.UpdateInProgressBuilds();
        }

        public void Abort()
        {
            aborted = true;

            foreach (ItemCost cost in menuItem.priceItems)
            {
                Gamesystem.Instance.Status.AddResource(cost.ammount, cost.resource, true, true);
            }

            if (owner.BuildQueueDisplayNotifications())
            {
                Gamesystem.Instance.NotificationSystem.RemoveNotification(buildId);
            }

            if (progressDisplayGo != null)
            {
                GameObject.Destroy(progressDisplayGo);
                progressDisplayGo = null;
            }

            owner.UpdateInProgressBuilds();
        }
        
        public void SetVisible(bool b)
        {
            if (progressDisplayGo != null)
            {
                progressDisplayGo.SetActive(b);
            }
        }

        public void InitializeStatusGameobject(GameObject go)
        {
            progressDisplayGo = go;
            progressDisplayText = progressDisplayGo.transform.Find("Status").GetComponent<TextMeshProUGUI>();
        }
    }

    public enum ScheduledBuildType
    {
        Worker,
        Warrior,
        Upgrade,
        Unlock
    }
}