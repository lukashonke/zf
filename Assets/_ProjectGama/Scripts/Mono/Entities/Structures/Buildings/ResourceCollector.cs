using System;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Newtonsoft.Json;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class ResourceCollector : StorageBox
    {
        public ResourceCollector()
        {
        }

        public override Type GetRepresentingTypeForGameobjectHolder()
        {
            return typeof(StorageBox);
        }
        
        public bool CanHarvest(Entity entity)
        {
            if (entity is Tree && GetCollectedResources().Contains(GameResource.Wood))
            {
                return true;
            }

            if (entity is Rock rock && GetCollectedResources().Contains(rock.resource))
            {
                return true;
            }

            return false;
        }

        private Dictionary<GameResource, int> buffer = new Dictionary<GameResource, int>();

        public override void DropAndStoreEntity(IEnumerable<Entity> dropped)
        {
            base.DropAndStoreEntity(dropped);
            
            buffer.Clear();

            foreach (Resource entity in dropped.OfType<Resource>())
            {
                switch (entity)
                {
                    case WoodResource wood:
                        if(!buffer.ContainsKey(GameResource.Wood)) buffer.Add(GameResource.Wood, 0);
                        buffer[GameResource.Wood]++;
                        break;
                    case StoneResource stone:
                        if(!buffer.ContainsKey(GameResource.Stone)) buffer.Add(GameResource.Stone, 0);
                        buffer[GameResource.Stone]++;
                        break;
                    case IronResource iron:
                        if(!buffer.ContainsKey(GameResource.Iron)) buffer.Add(GameResource.Iron, 0);
                        buffer[GameResource.Iron]++;
                        break;
                    case ExplosiumResource explosium:
                        if(!buffer.ContainsKey(GameResource.Explosium)) buffer.Add(GameResource.Explosium, 0);
                        buffer[GameResource.Explosium]++;
                        break;
                }
            }

            foreach (var kp in buffer)
            {
                switch (kp.Key)
                {
                    case GameResource.Wood:
                        Gamesystem.Instance.TextManager.Add($"+{kp.Value}", GetPosition(), TextManagerKeys.KeyResourceWoodReceive);
                        break;
                    case GameResource.Stone:
                        Gamesystem.Instance.TextManager.Add($"+{kp.Value}", GetPosition(), TextManagerKeys.KeyResourceStoneReceive);
                        break;
                    case GameResource.Iron:
                        Gamesystem.Instance.TextManager.Add($"+{kp.Value}", GetPosition(), TextManagerKeys.KeyResourceIronReceive);
                        break;
                    case GameResource.Explosium:
                        Gamesystem.Instance.TextManager.Add($"+{kp.Value}", GetPosition(), TextManagerKeys.KeyResourceExplosiumReceive);
                        break;
                }
            }
        }
    }
}
