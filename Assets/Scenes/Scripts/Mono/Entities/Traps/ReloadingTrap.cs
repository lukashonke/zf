using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    /// <summary>
    /// represents a trap that must be reloaded after firing (or is reloaded automatically)
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class ReloadingTrap : Trap
    {
        protected StatusbarData reloadBar;

        public override void Update()
        {
            base.Update();

            if (isReloading)
            {
                reloadBar.value += (int) (Time.deltaTime * 1000);

                statusbar.Recalculate(reloadBar);
            }
            else if (reloadBar.shown)
            {
                reloadBar.show = false;
                statusbar.Recalculate(reloadBar);
            }
        }

        public override void StartReloading(float workerReloadTrapSpeedMul)
        {
            base.StartReloading(workerReloadTrapSpeedMul);

            reloadBar.show = true;
            reloadBar.maxValue = (int) (workerReloadTrapSpeedMul * 1000);
            reloadBar.value = 0;
        }

        public override void Start()
        {
            base.Start();

            if (statusbar != null)
            {
                reloadBar = statusbar.LoadBar(StatusbarTypes.Reloadbar, false);
            }
        }
    }
}
