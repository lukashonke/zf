using System;
using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Util;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public enum StatusbarTypes
    {
        Aimbar,
        Reloadbar,
        Stress,
        ZombieRage, // TODO implement
        MeleeBar,
        Work,
        Castbar,
        Health
    }

    public class StatusbarData
    {
        public int maxValue;
        public int value;

        public string handlerId;

        /// <summary>
        /// if true, this statusbar is refreshed every game's frame, not manually via calling Recalculate()
        /// </summary>
        public bool refreshAutomatically;

        /// <summary>
        /// if true, this statusbar is marked to be shown
        /// </summary>
        public bool show;

        /// <summary>
        /// if true, this statusbar is currently shown
        /// </summary>
        public bool shown;

        public GameObject mainObject;
        public GameObject progressObject;

        public SpriteRenderer mainSr;
        public SpriteRenderer progressSr;

        public float offsetY;
        public float offsetX;

        public bool dirty;
    }

    /// <summary>
    /// Represents a generic progress bar linked to Entity.
    /// Eg reloading progress, aiming progress, etc.
    /// </summary>
    public class Statusbar : MonoBehaviour
    {
        public Dictionary<StatusbarTypes, StatusbarData> statusBars = new Dictionary<StatusbarTypes, StatusbarData>();

        public bool anyDirty;

        private int countShownStatusbars;

        public StatusbarData LoadBar(StatusbarTypes typ, bool refreshAutomatically)
        {
            StatusbarData d = new StatusbarData();

            GameObject go;
            switch (typ)
            {
                case StatusbarTypes.Aimbar:
                    go = this.gameObject.GetFirstChildOrNull("AimBar")?.gameObject;
                    break;
                case StatusbarTypes.Reloadbar:
                    go = this.gameObject.GetFirstChildOrNull("ReloadingBar")?.gameObject;
                    break;
                case StatusbarTypes.Stress:
                    go = this.gameObject.GetFirstChildOrNull("StressBar")?.gameObject;
                    break;
                case StatusbarTypes.ZombieRage:
                    go = this.gameObject.GetFirstChildOrNull("ZombieRageBar")?.gameObject;
                    break;
                case StatusbarTypes.MeleeBar:
                    go = this.gameObject.GetFirstChildOrNull("MeleeBar")?.gameObject;
                    break;
                case StatusbarTypes.Work:
                    go = this.gameObject.GetFirstChildOrNull("WorkBar")?.gameObject;
                    break;
                case StatusbarTypes.Health:
                    go = this.gameObject.GetFirstChildOrNull("Healthbar")?.gameObject;
                    break;
                case StatusbarTypes.Castbar:
                    var children = this.gameObject.GetChildrenWithName("CastBar");

                    if (children.Length > 0)
                    {
                        go = children[0].gameObject;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(typ), typ, null);
            }

            if (go == null)
            {
                return null;
            }

            go.transform.parent = this.gameObject.transform.parent;
            go.transform.rotation = Quaternion.identity;

            go.SetActive(false);

            d.show = false;
            d.offsetX = -go.transform.localScale.x;
            d.offsetY = Math.Abs((go.transform.position - this.gameObject.transform.position).magnitude);
            d.mainObject = go;

            if (typ == StatusbarTypes.Health)
            {
                d.progressObject = go.GetChildrenWithName("Health")[0].gameObject;
            }
            else
            {
                d.progressObject = go.GetChildrenWithName("Progress")[0].gameObject;
            }
            d.refreshAutomatically = refreshAutomatically;

            d.mainSr = go.GetComponent<SpriteRenderer>();
            d.progressSr = d.progressObject.GetComponent<SpriteRenderer>();

            statusBars.Add(typ, d);

            return d;
        }
        
        public void DoLateUpdate()
        {
            if (countShownStatusbars > 0)
            {
                foreach (var kp in statusBars)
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

        public bool RecalculateIfNeeded()
        {
            if (!anyDirty) return false;
            
            //if (countShownStatusbars > 0)
            {
                foreach (var kp in statusBars)
                {
                    if (kp.Value.dirty)
                    {
                        DoRecalculate(kp.Value);
                    }
                }
            }

            anyDirty = false; 

            return true;
        }
        
        public void DeleteMe()
        {
            foreach (var kp in statusBars)
            {
                Destroy(kp.Value.mainObject);
            }
        }

        public void DoRecalculate(StatusbarData data)
        {
            data.dirty = false;

            if (data.mainObject == null) return;
            
            if (!data.show && data.shown)
            {
                data.mainObject.SetActive(false);
                data.shown = false;
                countShownStatusbars--;
                return;
            }
            
            if (data.show && !data.shown)
            {
                data.mainObject.SetActive(true);
                data.shown = true;

                countShownStatusbars++;
            }
            
            if (data.shown)
            {
                //if (data.value > data.maxValue) data.value = data.maxValue;

                var scale = (data.value / (float) data.maxValue) * 1f;

                data.progressObject.transform.localScale = new Vector3(scale, 1, 1);
            }
        }

        public void Recalculate(StatusbarData data)
        {
            data.dirty = true;
            anyDirty = true;
            
            //Debug.Log("recalc: " + data.GetType().Name);
        }

        public void HideAll()
        {
            foreach (var kp in statusBars)
            {
                kp.Value.show = false;
                Recalculate(kp.Value);
            }
        }
    }
}