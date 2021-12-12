using Assets._ProjectGama.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Interfaces
{
    /// <summary>
    /// Interface for firing once by calling one method
    /// </summary>
    public interface ICanFire
    {
        void Fire(Vector3 target, Entity targetEntity);

        bool CanFire(Vector3 target);
    }
}
