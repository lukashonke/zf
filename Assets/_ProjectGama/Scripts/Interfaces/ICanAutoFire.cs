using System;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Interfaces
{
    /// <summary>
    /// Interface for firing controlled in the MonoBehaviour component - allows more precist controls in Update() methods every game frame
    /// </summary>
    public interface ICanAutoFire
    {
        void SetAutoShootTarget(Func<GameObject> target);
    }
}
