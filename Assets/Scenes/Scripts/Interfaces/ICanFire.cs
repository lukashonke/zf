using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Interfaces
{
    /// <summary>
    /// Interface for firing once by calling one method
    /// </summary>
    public interface ICanFire
    {
        void Fire(Vector3 target);
        void Fire(GameObject target);

        bool CanFire(Vector3 target);
        bool CanFire(GameObject target);
    }
}
