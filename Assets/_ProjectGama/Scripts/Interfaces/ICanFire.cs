using UnityEngine;

namespace Assets._ProjectGama.Scripts.Interfaces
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
