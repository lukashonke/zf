using System;
using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.MapEditors;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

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
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Build, buildId, $"Building {menuItem.label}", "Building, remaining time: " + seconds, float.MaxValue, icon, true, Abort);
                }
                else
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Build, buildId, $"Building {menuItem.label}", "In queue", float.MaxValue, icon, true, Abort);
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

            Gamesystem.Instance.NotificationSystem.RemoveNotification(buildId);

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

            Gamesystem.Instance.NotificationSystem.RemoveNotification(buildId);

            owner.UpdateInProgressBuilds();
        }
    }

    public enum ScheduledBuildType
    {
        Worker,
        Warrior,
        Upgrade
    }
}