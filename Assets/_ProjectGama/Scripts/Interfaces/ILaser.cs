
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Interfaces
{
    public interface ILaser
    {
        void DisablePrepare();
        
        GameObject Target { get; set; }
        Vector3 TargetPos { get; set; }
    }
}