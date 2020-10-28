using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using TMPro;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// handles day-night cycle
    /// </summary>
    public class DayNightManager : MonoBehaviour
    {
        public TextMeshProUGUI timeLabel;
        public bool isNight = false;

        public double secondsPerSecond = 60;

        private double totalGameSeconds = 21601;

        private int lastSecond;
        private int lastMinute;

        private int daylightStartMinutes = 60 * 6;
        private int daylightEndMinutes = 60 * 18;

        private float nextUpdateSkipToNightButtonTime = 0f;
        private float updateSkipToNightButtonInterval = 2f;

        public void Update()
        {
            UpdateTime();
        }

        public void SkipToNight()
        {
            if (!CanSkipToNight()) return;

            DateTime now = new DateTime();
            now = now.AddSeconds(totalGameSeconds);

            if (now.Hour < 18)
            {
                now = now.AddHours(-now.Hour).AddMinutes(-now.Minute).AddHours(18);

                double result = now.Subtract(DateTime.MinValue).TotalSeconds;


                totalGameSeconds = result;
            }
        }

        public void SkipToDay()
        {
            DateTime now = new DateTime();
            now = now.AddSeconds(totalGameSeconds);

            if (now.Hour < 8)
            {
                now = now.AddHours(-now.Hour).AddMinutes(-now.Minute).AddHours(8);
            }
            else if (now.Hour <= 23)
            {
                now = now.AddDays(1).AddHours(-now.Hour).AddMinutes(-now.Minute).AddHours(8);
            }

            double result = now.Subtract(DateTime.MinValue).TotalSeconds;

            totalGameSeconds = result;
        }

        public bool CanSkipToDay()
        {
            if (!isNight)
            {
                return false;
            }

            if (!Gamesystem.Instance.currentScenario.CanSkipToDay())
            {
                return false;
            }

            if (Gamesystem.Instance.GameobjectHolder.zombies.Any(z => z.isAlive))
            {
                return false;
            }

            return true;
        }

        public bool CanSkipToNight()
        {
            if (isNight)
            {
                return false;
            }

            /*if (!Gamesystem.Instance.currentLevel.IsFinished())
            {
                return false;
            }*/

            if (Gamesystem.Instance.GameobjectHolder.zombies.Any(z => z.isAlive))
            {
                return false;
            }

            return true;
        }

        public void ToggleNight(bool setNight)
        {
            isNight = setNight;

            if (isNight)
            {
                Lighting2D.commonSettings.darknessColor = Color.black;
                Lighting2D.dayLightingSettings.shadowDarkness = 0.9f;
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

                Gamesystem.Instance.currentScenario.OnNight();
            }
            else
            {
                Lighting2D.commonSettings.darknessColor = Color.white;
                Lighting2D.dayLightingSettings.shadowDarkness = 0.7f;

                foreach (Zombie zombie in Gamesystem.Instance.GameobjectHolder.zombies)
                    zombie.OnDay();

                foreach (Player player in Gamesystem.Instance.GameobjectHolder.players)
                {
                    player.OnDay();
                    player.PayDailyWage();
                }

                Gamesystem.Instance.Status.OnDay();

                foreach (Structure structure in Gamesystem.Instance.GameobjectHolder.structures.SelectMany(s => s.Value))
                    structure.OnDay();

                foreach (Trap trap in Gamesystem.Instance.GameobjectHolder.traps)
                    trap.OnDay();

                foreach (Entity entity in Gamesystem.Instance.GameobjectHolder.genericObjects.SelectMany(s => s.Value))
                    entity.OnDay();
            }
        }

        private void UpdateTime()
        {
            totalGameSeconds += secondsPerSecond * Time.deltaTime;

            int currentSeconds = (int)totalGameSeconds;

            if (currentSeconds != lastSecond) // only when seconds change
            {
                this.lastSecond = currentSeconds;

                int minutes = currentSeconds / 60 % 60;
                int hours = currentSeconds / 3600 % 24;
                int days = currentSeconds / (86400) % 24;

                timeLabel.text = $"{hours:D2}:{minutes:D2} D{days}";

                if (lastMinute != minutes)
                {
                    UpdateDaylight();
                    this.lastMinute = minutes;
                }

                if (nextUpdateSkipToNightButtonTime < Time.time)
                {
                    nextUpdateSkipToNightButtonTime = Time.time + updateSkipToNightButtonInterval;
                }
            }
        }

        private void UpdateDaylight()
        {
            int dayMinutes = (int)totalGameSeconds / 60 % 1440;

            float diff = 360 * (dayMinutes / (float)(daylightStartMinutes + daylightEndMinutes));

            int diffInt = (int) diff;

            Lighting2D.dayLightingSettings.sunDirection = diffInt;

            if (dayMinutes <= daylightStartMinutes || dayMinutes >= daylightEndMinutes)
            {
                if(!isNight) ToggleNight(true);
            }
            else
            {
                if(isNight) ToggleNight(false);
            }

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
