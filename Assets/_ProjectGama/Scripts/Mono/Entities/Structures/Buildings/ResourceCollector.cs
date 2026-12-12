using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Common.Attributes;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Environment;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using Newtonsoft.Json;
using UnityEngine;
using Tree = Assets._ProjectGama.Scripts.Mono.Entities.Environment.Tree;

namespace _ProjectGama.Scripts.Mono.Entities.Structures.Buildings
{
    [JsonObject(MemberSerialization.OptIn)]
    public abstract class ResourceCollector : StorageBox
    {
        [Upgradable]
        public int workersCount = 3;

        private List<Worker> workers;

        public ResourceCollector()
        {
        }

        public override Type GetRepresentingTypeForGameobjectHolder()
        {
            return typeof(StorageBox);
        }

        public override void Start()
        {
            base.Start();
            
            if (Gamesystem.Instance.resourceSettings.automaticWorkerManagement)
            {
                workers = new List<Worker>();
                StartCoroutine(WorkerManagementCoroutine());
            }
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            if (workers != null)
            {
                foreach (Worker worker in workers.ToArray())
                {
                    worker.DeleteMe();
                }
            }
        }

        private IEnumerator WorkerManagementCoroutine()
        {
            var waiter = new WaitForSeconds(1f);
            while (this != null && isAlive)
            {
                for (int i = workers.Count - 1; i >= 0; i--)
                {
                    var worker = workers[i];
                    if (worker == null || !worker.isAlive)
                    {
                        workers.RemoveAt(i);
                    }
                }
                
                //TODO replace delay when killed

                if (workers.Count < workersCount)
                {
                    for (int i = workers.Count; i < workersCount; i++)
                    {
                        var spawnedGo = Gamesystem.CreateObject(Gamesystem.Instance.GetPrefab(PrefabIds.Worker), GetPosition(), true);
                        var worker = spawnedGo.GetEntity() as Worker;
                        
                        workers.Add(worker);

                        OnWorkerSpawned(worker);
                    }
                }
                
                yield return waiter;
            }
        }

        private void OnWorkerSpawned(Worker worker)
        {
            var buffer = new Collider2D[4096];
            var count = Utils.GetObjectsAtPosition(GetPosition(), buffer, 20f);

            Entity nearestResource = null;
            float nearestResourceDist = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                var collider = buffer[i];
                if (collider == null || collider.gameObject == null) continue;

                var entity = collider.gameObject.GetEntity();
                if (entity == null || !entity.isAlive) continue;

                if (entity is Tree || entity is Rock)
                {
                    var dist = Utils.Dist2(entity.GetPosition(), this.GetPosition());
                    if (dist < nearestResourceDist)
                    {
                        nearestResource = entity;
                        nearestResourceDist = dist;
                    }
                }
            }

            if (nearestResource != null)
            {
                if (nearestResource is Tree)
                {
                    worker.SetWorkFocus(WorkerFocus.Woodcutter);
                }
                else
                {
                    worker.SetWorkFocus(WorkerFocus.Miner);
                }
            }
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
