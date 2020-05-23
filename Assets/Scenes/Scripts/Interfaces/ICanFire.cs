using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Interfaces
{
    public interface ICanFire
    {
        void Fire(Vector3 target);

        bool CanFire(Vector3 target);
    }
}
