using System;
using System.Collections.Generic;
using Assets.Scenes.Scripts.Util;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    public enum StatusbarTypes
    {
        Aimbar,
        Reloadbar,
        Stress,
        ZombieRage, // TODO implement
        MeleeReload
    }

    public class StatusbarData
    {
        public int maxValue;
        public int value;

        public bool refreshAutomatically;

        public bool show;
        public bool shown;

        public GameObject mainObject;
        public GameObject progressObject;

        public SpriteRenderer mainSr;
        public SpriteRenderer progressSr;

        public float offsetY;
        public float offsetX;
    }

    /// <summary>
    /// Represents a generic progress bar linked to Entity.
    /// Eg reloading progress, aiming progress, etc.
    /// </summary>
    public class Statusbar : MonoBehaviour
    {
        public Dictionary<StatusbarTypes, StatusbarData> data = new Dictionary<StatusbarTypes, StatusbarData>();
        private int count;
        private int countShown;

        public StatusbarData LoadBar(StatusbarTypes typ, bool refreshAutomatically)
        {
            StatusbarData d = new StatusbarData();

            GameObject go;
            switch (typ)
            {
                case StatusbarTypes.Aimbar:
                    go = this.gameObject.GetChildrenWithName("AimBar")[0].gameObject;
                    break;
                case StatusbarTypes.Reloadbar:
                    go = this.gameObject.GetChildrenWithName("ReloadingBar")[0].gameObject;
                    break;
                case StatusbarTypes.Stress:
                    go = this.gameObject.GetChildrenWithName("StressBar")[0].gameObject;
                    break;
                case StatusbarTypes.ZombieRage:
                    go = this.gameObject.GetChildrenWithName("ZombieRageBar")[0].gameObject;
                    break;
                case StatusbarTypes.MeleeReload:
                    go = this.gameObject.GetChildrenWithName("MeleeBar")[0].gameObject;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(typ), typ, null);
            }

            go.transform.parent = this.gameObject.transform.parent;
            go.transform.rotation = Quaternion.identity;

            go.SetActive(false);

            d.show = false;
            d.offsetX = -go.transform.localScale.x;
            d.offsetY = Math.Abs((go.transform.position - this.gameObject.transform.position).magnitude);
            d.mainObject = go;
            d.progressObject = go.GetChildrenWithName("Progress")[0].gameObject;
            d.refreshAutomatically = refreshAutomatically;

            d.mainSr = go.GetComponent<SpriteRenderer>();
            d.progressSr = d.progressObject.GetComponent<SpriteRenderer>();

            data.Add(typ, d);

            count++;

            return d;
        }
   
        void LateUpdate()
        {
            if (countShown > 0)
            {
                foreach (var kp in data)
                {
                    if (kp.Value.shown)
                    {
                        kp.Value.mainObject.transform.position = this.gameObject.transform.position + new Vector3(kp.Value.offsetX, kp.Value.offsetY, 0);
                    }

                    if (kp.Value.refreshAutomatically)
                    {
                        Recalculate(kp.Value);
                    }
                }
            }
        }

        public void Recalculate(StatusbarData data)
        {
            if (!data.show && data.shown)
            {
                data.mainObject.SetActive(false);
                data.shown = false;
                countShown--;
                return;
            }
            
            if (data.show && !data.shown)
            {
                data.mainObject.SetActive(true);
                data.shown = true;

                countShown++;
            }

            if (data.shown)
            {
                //if (data.value > data.maxValue) data.value = data.maxValue;

                var scale = (data.value / (float) data.maxValue) * 1f;

                data.progressObject.transform.localScale = new Vector3(scale, 1, 1);
            }
        }

        public void HideAll()
        {
            foreach (var kp in data)
            {
                kp.Value.show = false;
                Recalculate(kp.Value);
            }
        }
    }
}