using System;
using System.Collections;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace _ProjectGama.Scripts.Common.Aiming
{
    [Serializable]
    public abstract class PlayerAiming
    {
        [HideInInspector] public bool abortOnRightClick = true;

        public PlayerAiming()
        {
        }

        public abstract IEnumerator AimingTick(Entity entity);

        public abstract ClickAimResult OnLeftClick(Entity entity);
        
        public virtual ClickAimResult OnRightClick(Entity entity)
        {
            return abortOnRightClick ? ClickAimResult.StopAiming : ClickAimResult.None;
        }

        public abstract void OnCancel(Entity entity);
    }

    public struct PlayerAimingState
    {
        public bool abort;

        public string id;

        public bool confirmed;
        public Vector3 position;

        public Action<AimingCallbackType> callback;

        public Vector2[] polygonPositions;
    }

    public enum ClickAimResult
    {
        None,
        StopAiming
    }

    public enum AimingCallbackType
    {
        None,
        Confirm
    }
}