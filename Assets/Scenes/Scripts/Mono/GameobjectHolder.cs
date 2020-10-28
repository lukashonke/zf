using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using Assets.Scenes.Scripts.Mono.Entities.Traps;
using Assets.Scenes.Scripts.Mono.Rooms;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// holds references to all objects
    /// </summary>
    public class GameobjectHolder : MonoBehaviour
    {
        public static GameobjectHolder Instance;

        // key = prefab instance, value = prefab
        public Dictionary<long, Entity> references = new Dictionary<long, Entity>();

        public List<Player> players = new List<Player>();
        public List<Zombie> zombies = new List<Zombie>();
        public List<Trap> traps = new List<Trap>();
        public Dictionary<Type, List<Structure>> structures = new Dictionary<Type, List<Structure>>();
        public List<StorageBox> storages = new List<StorageBox>();
        public Dictionary<Type, List<Entity>> genericObjects = new Dictionary<Type, List<Entity>>();
        public List<Room> rooms = new List<Room>();
        public Dictionary<Vector3Int, int> customFloors = new Dictionary<Vector3Int, int>();

        public void Awake()
        {
            Instance = this;
        }

        public void AddStructure(Structure s)
        {
            if (!structures.ContainsKey(s.GetType()))
            {
                structures.Add(s.GetType(), new List<Structure>());
            }

            structures[s.GetType()].Add(s);
        }

        public void RemoveStructure(Structure s)
        {
            if (!structures.ContainsKey(s.GetType()))
            {
                structures.Add(s.GetType(), new List<Structure>());
            }

            structures[s.GetType()].Remove(s);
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
    }
}
