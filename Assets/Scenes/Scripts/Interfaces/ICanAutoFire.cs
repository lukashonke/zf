using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Interfaces
{
    /// <summary>
    /// Interface for firing controlled in the MonoBehaviour component - allows more precist controls in Update() methods every game frame
    /// </summary>
    public interface ICanAutoFire
    {
        void SetAutoShootTarget(Func<GameObject> target);
    }
}
