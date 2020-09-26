using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono.Entities.Item;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    public class LargeWoodStorageBox : StorageBox
    {
        public LargeWoodStorageBox()
        {
            width = 2;
        }

        public override int Capacity()
        {
            return 50;
        }

        public override BoxType GetStorageBoxType()
        {
            return BoxType.Wood;
        }

        public List<Resource> resourceEntities = new List<Resource>();
        //TODO save / restore

        public override void AddDropped(List<Resource> dropped)
        {
            foreach (Resource entity in dropped)
            {
                var bounds = collider.bounds;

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
        }

        public override List<Resource> Retrieve(GameResource resource, int ammount)
        {
            var retValue = base.Retrieve(resource, ammount);

            if (retValue != null)
            {
                foreach (Resource resource1 in resourceEntities.Take(retValue.Count))
                {
                    resource1.DeleteMe();
                }
            }

            return retValue;
        }

        //TODo render wood inside
    }
}
