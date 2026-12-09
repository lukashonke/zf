using System;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using TMPro;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// TODO rename to TimeManager
    /// </summary>
    public class TimeManager : MonoBehaviour
    {
        public const double secondsPerSecond = 144;

        private double startAtSeconds = 21600; // 6:00 in the morning 
        private double totalGameSeconds;

        private int lastSecond;
        private int lastMinute;

        //private int daylightStartMinutes = 60 * 6;
        //private int daylightEndMinutes = 60 * 18;

        public void Start()
        {
            totalGameSeconds = startAtSeconds;

            Time.timeScale = Constants.timeScaleStart;
        }

        public void Update()
        {
            UpdateTime();
        }

        public double GetTimeInGameSeconds()
        {
            return totalGameSeconds;
        }

        /// <summary>
        /// simulated seconds since the level started; attack waves are scheduled in these units
        /// </summary>
        public double GetSecondsSinceStart()
        {
            return (totalGameSeconds - startAtSeconds) / secondsPerSecond;
        }

        /*public void ToggleNight(bool setNight)
        {
            isNight = setNight;

            if (isNight)
            {
                //Lighting2D.DarknessColor = new Color(0, 0, 0, 0.9f);

                foreach (Zombie zombie in Gamesystem.Instance.GameobjectHolder.zombies)
                    zombie.OnNight();

                foreach (Player player in Gamesystem.Instance.GameobjectHolder.players)
                    player.OnNight();

                foreach (Structure structure in Gamesystem.Instance.GameobjectHolder.structures.SelectMany(s => s.Value))
                    structure.OnNight();

                foreach (Trap trap in Gamesystem.Instance.GameobjectHolder.traps)
                    trap.OnNight();

                foreach (Entity entity in Gamesystem.Instance.GameobjectHolder.genericObjects.SelectMany(s => s.Value))
                    entity.OnNight();

                Gamesystem.Instance.AttackSettings.OnNight();
            }
            else
            {
                //Lighting2D.DarknessColor = new Color(1, 1, 1, 0.7f);

                foreach (Zombie zombie in Gamesystem.Instance.GameobjectHolder.zombies)
                    zombie.OnDay();

                foreach (Player player in Gamesystem.Instance.GameobjectHolder.players)
                {
                    player.OnDay();
                }

                Gamesystem.Instance.Status.OnDay();

                foreach (Structure structure in Gamesystem.Instance.GameobjectHolder.structures.SelectMany(s => s.Value))
                    structure.OnDay();

                foreach (Trap trap in Gamesystem.Instance.GameobjectHolder.traps)
                    trap.OnDay();

                foreach (Entity entity in Gamesystem.Instance.GameobjectHolder.genericObjects.SelectMany(s => s.Value))
                    entity.OnDay();
            }
        }*/

        private float nextAddActivityPoints;

        private void UpdateTime()
        {
            totalGameSeconds += secondsPerSecond * Time.deltaTime;

            if (Time.time > nextAddActivityPoints)
            {
                nextAddActivityPoints = Time.time + 1f;
                Gamestatus.Instance.AddActivityPoints(Constants.activityPointsPerSecond, false);
            }

            int currentSeconds = (int)totalGameSeconds;

            if (currentSeconds != lastSecond) // only when seconds change
            {
                this.lastSecond = currentSeconds;

                int minutes = currentSeconds / 60 % 60;
                int hours = currentSeconds / 3600 % 24;
                int days = currentSeconds / (86400) % 24;

                //timeLabel.text = $"{hours:D2}:{minutes:D2} D{days}";

                if (lastMinute != minutes)
                {
                    UpdateDaylight();
                    this.lastMinute = minutes;

                    var secondsSinceStart = (int) ((totalGameSeconds - startAtSeconds) / secondsPerSecond);

                    Gamesystem.Instance.AttackSettings.OnTimeTick(secondsSinceStart, Gamestatus.Instance.activityPointsNoKilling);

                    if (GameobjectHolder.Instance.genericObjects.ContainsKey(typeof(ZombieHole)))
                    {
                        foreach (var zombieHole in GameobjectHolder.Instance.genericObjects[typeof(ZombieHole)])
                        {
                            if (zombieHole is ZombieHole hole)
                            {
                                hole.OnTimeTick(secondsSinceStart, Gamestatus.Instance.activityPointsNoKilling);
                            }
                        }
                    }
                }
            }
        }

        private void UpdateDaylight()
        {
            int dayMinutes = (int)totalGameSeconds / 60 % 1440;

            //float diff = 360 * (dayMinutes / (float)(daylightStartMinutes + daylightEndMinutes));

            //int diffInt = (int) diff;
            //Lighting2D.DayLightingSettings.direction = diffInt;

            /*if (dayMinutes <= daylightStartMinutes || dayMinutes >= daylightEndMinutes)
            {
                if(!isNight) ToggleNight(true);
            }
            else
            {
                if(isNight) ToggleNight(false);
            }*/

            /*if (dayMinutes > daylightEndMinutes)
            {
                ToggleNight(true);
            }

            if (dayMinutes > daylightStartMinutes)
            {
                ToggleNight(false);
            }*/

            // tma = 0
            // svetlo = 1

            //Lighting2D.commonSettings.darknessColor = new Color(0, 0, 0);
        }
    }
}
