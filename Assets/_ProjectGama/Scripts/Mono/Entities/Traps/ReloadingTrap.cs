using System.Collections;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Traps
{
    /// <summary>
    /// represents a trap that must be reloaded after firing (or is reloaded automatically)
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class ReloadingTrap : Trap
    {
        [FoldoutGroup("References")][HideInInspector]
        public StatusbarData reloadBar;

        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")]
        public string reloadStartSound;

        [SoundGroup] [FoldoutGroup("Sounds")] [Tooltip("TODO")]
        public string reloadEndSound;

        //public abstract bool CanReload();

        public override void DoUpdate()
        {
            base.DoUpdate();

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

        public override void StartReloading(float reloadDuration)
        {
            base.StartReloading(reloadDuration);

            if(reloadBar != null)
            {
                reloadBar.show = true;
                reloadBar.maxValue = (int) (reloadDuration * 1000);
                reloadBar.value = 0;
            }

            if (reloadIndicator != null)
            {
                reloadIndicator.UpdateState(forcedIndicatorState);
            }

            PlaySound(reloadStartSound);
        }

        public override void StopReloading()
        {
            base.StopReloading();
            
            reloadBar.show = false;
            statusbar.Recalculate(reloadBar);
        }

        public override void Reload(bool sendMsg)
        {
            base.Reload(sendMsg);

            if (reloadIndicator != null)
            {
                reloadIndicator.UpdateState(forcedIndicatorState);
            }

            MasterAudio.StopAllSoundsOfTransform(transform);
            PlaySound(reloadEndSound);
        }

        public void SetUnloaded()
        {
            if (reloadIndicator != null)
            {
                reloadIndicator.UpdateState(forcedIndicatorState);
            }

            if (Gamesystem.Instance.upgradableConstants.automaticTrapReload)
            {
                StartCoroutine(AutomaticReloadCoroutine(GetTrapReloadSpeed()));
            }
        }

        private IEnumerator AutomaticReloadCoroutine(float reloadDuration)
        {
            StartReloading(reloadDuration);

            yield return new WaitForSeconds(reloadDuration);
            
            StopReloading();
            Reload(true);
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
