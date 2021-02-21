using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    /// <summary>
    /// represent a box for storing wood
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class LargeWoodStorageBox : StorageBox
    {
        [FoldoutGroup("Storage")]
        public List<Resource> resourceEntities = new List<Resource>();
        //TODO save / restore

        public LargeWoodStorageBox()
        {
            width = 2;
        }

        public override BoxType GetStorageBoxType()
        {
            return BoxType.Wood;
        }

        public override void DropAndStoreEntity(IEnumerable<Entity> dropped)
        {
            foreach (Resource entity in dropped.OfType<Resource>())
            {
                var bounds = triggerCollider.bounds;

                Vector2 rectPos = this.transform.position;

                float rectHeight  = bounds.extents.y;
                float rectWidth  = bounds.extents.x;

                float xpos = rectPos.x + Random.Range(-rectWidth, rectWidth);
                float ypos = rectPos.y + Random.Range(-rectHeight, rectHeight);

                entity.transform.position = new Vector2(xpos, ypos);

                if (!resources.ContainsKey(entity.GetResourceType()))
                {
                    resources.Add(entity.GetResourceType(), 0);
                }
                resources[entity.GetResourceType()] += 1;

                resourceEntities.Add(entity);

                //Gamesystem.Instance.Status.AddResource(1, entity.GetResourceType());
                //entity.DeleteMe();
            }

            RecalcTakenCapacity();
            UpdatePermanentTextInfo();
        }

        public override List<Resource> Retrieve(GameResource resource, int ammount, bool removeFromGlobalStorage)
        {
            var retValue = base.Retrieve(resource, ammount, false);

            if (retValue != null)
            {
                foreach (Resource resource1 in resourceEntities.Take(retValue.Count).ToList())
                {
                    resource1.DeleteMe();
                    resourceEntities.Remove(resource1);
                }
            }

            return retValue;
        }

        public override bool ResourcesStoredCountToGlobalResources()
        {
            return false;
        }
    }
}
