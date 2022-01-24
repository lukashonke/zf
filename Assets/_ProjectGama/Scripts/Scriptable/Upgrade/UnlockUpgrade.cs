using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Common;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    [CreateAssetMenu(fileName = "Unlock", menuName = "Gama/Upgrades/Upgrade - unlock only")]
    public class UnlockUpgrade : Purchasable
    {
        public List<PrefabIds> unlocks = new List<PrefabIds>();
    }
}