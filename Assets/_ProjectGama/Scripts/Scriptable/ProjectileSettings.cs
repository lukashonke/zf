using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "Projectile Settings", menuName = "Gama/Configuration/Projectile Settings")]
    public class ProjectileSettings : SerializedScriptableObject
    {
        public Dictionary<GameResource, GameObject> defaultProjectiles = new Dictionary<GameResource, GameObject>();

        [OdinSerialize]
        public List<OverrideProjectile> overrideProjectile = new List<OverrideProjectile>();

        private Dictionary<PrefabIds, OverrideProjectile> overrideProjectilesDict = null;

        public GameObject GetProjectile(GameResource ammoType, PrefabIds prefabId)
        {
            if(overrideProjectilesDict.TryGetValue(prefabId, out OverrideProjectile overrideProjectile))
            {
                if (overrideProjectile.projectiles.TryGetValue(ammoType, out var projectile))
                {
                    return projectile;
                }
                else
                {
                    return defaultProjectiles[ammoType];
                }
            }
            
            return defaultProjectiles[ammoType];
        }

        public void Initialize()
        {
            overrideProjectilesDict = overrideProjectile.ToDictionary(t => t.prefabId, y => y);
        }
    }

    public class OverrideProjectile
    {
        public PrefabIds prefabId;
        
        
        public Dictionary<GameResource, GameObject> projectiles = new Dictionary<GameResource, GameObject>();
    }
}
