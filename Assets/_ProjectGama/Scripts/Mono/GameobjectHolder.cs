using System;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Movement.ZP;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using FoW;
using Pathfinding.RVO;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;
using Random = UnityEngine.Random;

namespace Assets._ProjectGama.Scripts.Mono
{
    /// <summary>
    /// holds references to all objects
    /// </summary>
    public class GameobjectHolder : MonoBehaviour
    {
        public static GameobjectHolder Instance;

        public Dictionary<long, Entity> references = new Dictionary<long, Entity>();
        public List<Entity> entities = new List<Entity>();

        public List<FowUnmask> fowDrawInfos = new List<FowUnmask>();

        public List<Player> soldiers = new List<Player>();
        public List<Player> workers = new List<Player>();
        public IEnumerable<Player> players => soldiers.Union(workers);
        public List<Zombie> zombies = new List<Zombie>();
        public List<Trap> traps = new List<Trap>();
        public Dictionary<Type, List<Structure>> structures = new Dictionary<Type, List<Structure>>();
        public List<StorageBox> storages = new List<StorageBox>();
        public Dictionary<Type, List<Entity>> genericObjects = new Dictionary<Type, List<Entity>>();
        public List<Room> rooms = new List<Room>();
        public Dictionary<Vector3Int, int> customFloors = new Dictionary<Vector3Int, int>();
        public List<ConstructionEntity> constructionEntities = new List<ConstructionEntity>();
        public List<Structure> buildings = new List<Structure>();

        public Dictionary<PrefabIds, List<Entity>> entitiesByPrefabId = new Dictionary<PrefabIds, List<Entity>>();

        public List<Character> movables = new List<Character>();

        private GamaPathJob gamaPathJob;
        private ProjectilesJob projectilesJob;
        private StatusbarJob statusbarJob;

        private List<Projectile> interpolatedProjectiles = new List<Projectile>();

        private List<Statusbar> statusBars = new List<Statusbar>();

        public void Awake()
        {
            Instance = this;

            Gamesystem.Instance.FogOfWar.fowDrawInfos = fowDrawInfos;
        }

        public void Start()
        {
            gamaPathJob = new GamaPathJob(this, RVOSimulator.active);
            projectilesJob = new ProjectilesJob();
            
            statusbarJob = new StatusbarJob();
            statusbarJob.Start(this, statusBars);
        }

        public void Update()
        {
            projectilesJob.Update(interpolatedProjectiles);

            for (var index = entities.Count - 1; index >= 0; index--)
            {
                Entity entity = entities[index];

                try
                {
                    entity.DoUpdate();
                }
                catch (Exception e)
                {
                    Debug.LogError("Error in Update: " + e);
                }
            }
        }

        public void FixedUpdate()
        {
            gamaPathJob.FixedUpdate();
            projectilesJob.FixedUpdate(interpolatedProjectiles);
            
            for (var index = entities.Count - 1; index >= 0; index--)
            {
                Entity entity = entities[index];
                
                try
                {
                    entity.DoFixedUpdate();
                }
                catch (Exception e)
                {
                    Debug.LogError("Error in FixedUpdate: " + e);
                }
            }
        }

        public void LateUpdate()
        {
            statusbarJob.LateUpdate(statusBars);
        }

        public void AddEntity(Entity e)
        {
            if (!entitiesByPrefabId.ContainsKey(e.prefabId))
            {
                entitiesByPrefabId.Add(e.prefabId, new List<Entity>());
            }

            entitiesByPrefabId[e.prefabId].Add(e);
        }

        public void RemoveEntity(Entity e)
        {
            if (!entitiesByPrefabId.ContainsKey(e.prefabId))
            {
                entitiesByPrefabId.Add(e.prefabId, new List<Entity>());
            }

            entitiesByPrefabId[e.prefabId].Remove(e);
        }

        //TODO - this method does not contain all entities (yet), for performance reasons, only those that call AddEntity
        public List<Entity> GetEntitiesByPrefabId(PrefabIds id)
        {
            if (entitiesByPrefabId.TryGetValue(id, out var entities)) return entities;
            return null;
        }

        public void AddStructure(Structure s)
        {
            if (!structures.ContainsKey(s.GetRepresentingTypeForGameobjectHolder()))
            {
                structures.Add(s.GetRepresentingTypeForGameobjectHolder(), new List<Structure>());
            }

            structures[s.GetRepresentingTypeForGameobjectHolder()].Add(s);
        }

        public void RemoveStructure(Structure s)
        {
            if (!structures.ContainsKey(s.GetRepresentingTypeForGameobjectHolder()))
            {
                structures.Add(s.GetRepresentingTypeForGameobjectHolder(), new List<Structure>());
            }

            structures[s.GetRepresentingTypeForGameobjectHolder()].Remove(s);
        }

        public void AddGenericObject(Entity s)
        {
            if (!genericObjects.ContainsKey(s.GetType()))
            {
                genericObjects.Add(s.GetType(), new List<Entity>());
            }

            genericObjects[s.GetType()].Add(s);
        }

        public void RemoveGenericObject(Entity s)
        {
            if (!genericObjects.ContainsKey(s.GetType()))
            {
                genericObjects.Add(s.GetType(), new List<Entity>());
            }

            genericObjects[s.GetType()].Remove(s);
        }

        public Entity GetRandomPlayer()
        {
            var alivePlayers = players.Where(p => p.isAlive).ToArray();

            return alivePlayers[Random.Range(0, alivePlayers.Count())];
        }

        public void AddMovable(Character character)
        {
            movables.Add(character);
        }

        public void RemoveMovable(Character character)
        {
            movables.Remove(character);
        }
        
        public void AddInterpolatedProjectile(Projectile projectile)
        {
            interpolatedProjectiles.Add(projectile);
        }

        public void RemoveInterpolatedProjectile(Projectile projectile)
        {
            interpolatedProjectiles.Remove(projectile);
        }
        
        public void AddStatusBar(Statusbar sb)
        {
            statusBars.Add(sb);
        }

        public void RemoveStatusBar(Statusbar sb)
        {
            statusBars.Remove(sb);
        }
    }
}
