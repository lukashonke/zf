using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Item;
using Assets.Scenes.Scripts.Mono.Levels;
using Newtonsoft.Json;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class LargeCorpseStorageBox : StorageBox
    {
        public Dictionary<(ZombieType, ZombieCorpseDamage), int> storedZombies = new Dictionary<(ZombieType, ZombieCorpseDamage), int>();

        public LargeCorpseStorageBox()
        {
            width = 2;

            foreach (ZombieType zombieType in Enum.GetValues(typeof(ZombieType)))
            {
                foreach (ZombieCorpseDamage zombieCorpseDamage in Enum.GetValues(typeof(ZombieCorpseDamage)))
                {
                    storedZombies.Add((zombieType, zombieCorpseDamage), 0);
                }
            }
        }

        public override BoxType GetStorageBoxType()
        {
            return BoxType.Corpse;
        }

        public List<Resource> resourceEntities = new List<Resource>();
        //TODO save / restore

        public override void AddDropped(List<Entity> dropped)
        {
            //TODO add zombie corpse management

            foreach (var zombie in dropped.OfType<Zombie>())
            {
                storedZombies[(zombie.zombieType, ZombieCorpseDamage.None)]++;

                Gamesystem.Instance.Status.AddZombieCorpse(zombie.zombieType, ZombieCorpseDamage.None, 1);

                //zombie.ScheduleBeSold(10f);
            }

            /*foreach (Resource entity in dropped)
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
            }*/

            UpdatePermanentTextInfo();
        }

        public override List<Resource> Retrieve(GameResource resource, int ammount)
        {
            UpdatePermanentTextInfo();

            throw new NotImplementedException();

            /*var retValue = base.Retrieve(resource, ammount);

            if (retValue != null)
            {
                foreach (Resource resource1 in resourceEntities.Take(retValue.Count))
                {
                    resource1.DeleteMe();
                }
            }

            return retValue;*/
        }
    }
}
