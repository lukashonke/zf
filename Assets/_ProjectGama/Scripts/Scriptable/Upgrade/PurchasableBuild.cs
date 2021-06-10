using Assets._ProjectGama.Scripts.Common;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable.Upgrade
{
    [CreateAssetMenu(fileName = "Build", menuName = "Gama/Upgrades/Build Order")]
    public class PurchasableBuild : Purchasable
    {
        public PrefabIds prefab;
    }
}