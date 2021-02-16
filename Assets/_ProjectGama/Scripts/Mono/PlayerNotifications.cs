using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class PlayerNotifications : SerializedMonoBehaviour
    {
        public bool notifyAboutStorage = true;
        public bool notifyAboutMorgue = true;
        public bool notifyAboutWarriorQuarters = true;
        public bool notifyAboutWorkerQuarters = true;
        public bool notifyAboutWorkshop = true;
        public bool notifyAboutFarm = true;

        public bool adviceAboutFood = true;
        public bool adviceAboutWood = true;
        public bool adviceAboutStone = true;

        public void Start()
        {
            StartCoroutine(NotificationCoroutine());
        }

        private IEnumerator NotificationCoroutine()
        {
            var waiter = new WaitForSeconds(1f);
            while (true)
            {
                UpdateNotifications();
                yield return waiter;
            }
        }

        private float nextPlayerPaidCheck = 0;
        private float playerPaidCheckInterval = 10f;

        private void UpdateNotifications()
        {
            int notificationId;

            if (Time.time > nextPlayerPaidCheck)
            {
                nextPlayerPaidCheck = Time.time + playerPaidCheckInterval;

                notificationId = "unpaid-units".GetHashCode();
                if (GameobjectHolder.Instance.players.Any(p => p.isAlive && p.daysNotPaid > 0))
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, notificationId, $"Units were not paid.", "Some of your soldiers or workers were not paid.", float.MaxValue, Gamesystem.References.resourceMoneyIcon);
                }
                else
                {
                    Gamesystem.Instance.NotificationSystem.RemoveNotification(notificationId);
                }

                notificationId = "unfed-units".GetHashCode();
                if (GameobjectHolder.Instance.players.Any(p => p.isAlive && p.daysNotFed > 0))
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, notificationId, $"Units were not fed.", "Some of your soldiers or workers were not fed.", float.MaxValue, Gamesystem.References.resourceFoodIcon);
                }
                else
                {
                    Gamesystem.Instance.NotificationSystem.RemoveNotification(notificationId);
                }
            }

            notificationId = "no-resourcestorage".GetHashCode();
            if (notifyAboutStorage && !GameobjectHolder.Instance.rooms.Any(r => r.GetRoomType() == RoomType.Storage && r.CanFunction()))
            {
                Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, notificationId, $"Build a Storage.", "Storage allows you to gather and use various resources.", float.MaxValue, Gamesystem.References.genericIcon);
            }
            else
            {
                if (notifyAboutStorage)
                {
                    Gamesystem.Instance.NotificationSystem.RemoveNotification(notificationId);
                    notifyAboutStorage = false;
                }

                /*notificationId = "no-zombiestorage".GetHashCode();
                if (notifyAboutMorgue)
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, notificationId, $"Build a Morgue.", "Morgue allows you to store and extract enemy corpses.", float.MaxValue, Gamesystem.References.genericIcon);
                }
                else*/
                {
                    /*if (notifyAboutMorgue)
                    {
                        Gamesystem.Instance.NotificationSystem.RemoveNotification(notificationId);
                        notifyAboutMorgue = false;
                    }*/

                    /*if (adviceAboutFood)
                    {
                        Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info, "advice-getfood".GetHashCode(), $"Focus on finding food", "Your units want to eat. No food makes them less effective.", float.MaxValue, Gamesystem.References.resourceFoodIcon);
                        adviceAboutFood = false;
                    }*/

                    if (adviceAboutWood)
                    {
                        Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info, "advice-getwood".GetHashCode(), $"Focus on collecting wood", "Wood is used to build basic traps and structures, like walls.", float.MaxValue, Gamesystem.References.resourceWoodIcon);
                        adviceAboutWood = false;
                    }

                    if (notifyAboutWarriorQuarters)
                    {
                        notificationId = "no-warrior-portal".GetHashCode();
                        if (!GameobjectHolder.Instance.rooms.Any(r => r.GetRoomType() == RoomType.WarriorQuarters && r.CanFunction()))
                        {
                            Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, notificationId, $"Build a Warrior Quarters.", "Warrior Quarters allows you to hire warriors.", float.MaxValue, Gamesystem.References.genericIcon);
                        }
                        else
                        {
                            Gamesystem.Instance.NotificationSystem.RemoveNotification(notificationId);
                            notifyAboutWarriorQuarters = false;
                        }
                    }

                    if (notifyAboutWorkerQuarters)
                    {
                        notificationId = "no-worker-portal".GetHashCode();
                        if (!GameobjectHolder.Instance.rooms.Any(r => r.GetRoomType() == RoomType.WorkerQuarters && r.CanFunction()))
                        {
                            Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, notificationId, $"Build a Worker Quarters.", "Worker Quarters allows you to hire workers.", float.MaxValue, Gamesystem.References.genericIcon);
                        }
                        else
                        {
                            Gamesystem.Instance.NotificationSystem.RemoveNotification(notificationId);
                            notifyAboutWorkerQuarters = false;
                        }
                    }

                    if (Gamestatus.Instance.GetFreePopulationLimit() == 0 && notifyAboutFarm)
                    {
                        Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info, "advice-getfarm".GetHashCode(), $"Build a Farm", "Farm increases your population limit.", float.MaxValue, Gamesystem.References.resourceWheatIcon);
                        notifyAboutFarm = false;
                    }

                    if (adviceAboutStone && !notifyAboutWarriorQuarters)
                    {
                        Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Info, "advice-getstone".GetHashCode(), $"Focus on finding stone", "Stone allows you build more advanced traps and structures.", float.MaxValue, Gamesystem.References.resourceStoneIcon);
                        adviceAboutStone = false;
                    }

                    if (notifyAboutWorkshop)
                    {
                        notificationId = "no-workshop".GetHashCode();
                        if (!GameobjectHolder.Instance.rooms.Any(r => r.GetRoomType() == RoomType.Workshop && r.CanFunction()))
                        {
                            Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, notificationId, $"Build a Workshop.", "Workshop allows you to craft ammunition for soldiers and traps.", float.MaxValue, Gamesystem.References.genericIcon);
                        }
                        else
                        {
                            Gamesystem.Instance.NotificationSystem.RemoveNotification(notificationId);
                            notifyAboutWorkshop = false;
                        }
                    }
                }

                /*notificationId = "not-enough-food".GetHashCode();
                if (!Gamesystem.Instance.Status.HasResource(1, GameResource.Food) && GameobjectHolder.Instance.players.Any())
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, notificationId, $"Not enough food for your units!", "Your workers and soldiers will not regenerate HP.", float.MaxValue, Utils.GetResourceIcon(GameResource.Food));
                }
                else
                {
                    Gamesystem.Instance.NotificationSystem.RemoveNotification(notificationId);
                }*/

                /*notificationId = "not-enough-money".GetHashCode();
                if (!Gamesystem.Instance.Status.HasResource(1, GameResource.Money) && GameobjectHolder.Instance.players.Any())
                {
                    Gamesystem.Instance.NotificationSystem.AddNotification(NotificationSystem.MessageType.Warning, notificationId, $"Not enough money!", "Your workers and soldiers will be unpaid and will not regenerate HP.", float.MaxValue, Utils.GetResourceIcon(GameResource.Money));
                }
                else
                {
                    Gamesystem.Instance.NotificationSystem.RemoveNotification(notificationId);
                }*/
            }
        }
    }
}
