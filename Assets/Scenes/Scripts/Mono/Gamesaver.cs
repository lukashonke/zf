using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEditor;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// handles saving and loading
    /// </summary>
    public class Gamesaver : MonoBehaviour
    {
        public static Gamesaver Instance;

        

        void Awake()
        {
            Instance = this;
        }

        public void Save(string name)
        {
            var path = Path.Combine(Application.persistentDataPath, "Saves", $"{name}.dat");

            var selector = GameobjectSelector.Instance;

            var settings = new ES3Settings();

            // tilemaps
            var grid = Gamesystem.Instance.Grid;

            var tilemap = Gamesystem.Instance.StructuresTilemap;

            foreach (var pos in tilemap.cellBounds.allPositionsWithin)
            {   
                Vector3Int localPlace = new Vector3Int(pos.x, pos.y, pos.z);
                var tilebase = tilemap.GetTile(localPlace);
                if (tilebase != null)
                {

                    //TODO serialize and save
                }
            }

            //TODO serialize grid.. how?
            
            // soldiers
            var soldierIds = selector.players.Where(p => p is Soldier).Select(p => p.GetSaveId()).ToList();
            ES3.Save("soldiers", soldierIds);
            foreach (var soldier in selector.players.Where(p => p is Soldier).Cast<Soldier>())
            {
                var key = soldier.GetSaveId().ToString();

                ES3.Save($"{key}-pos", soldier.gameObject.transform.position, settings);
                ES3.Save($"{key}-data", soldier, settings);
            }

            // workers
            var workerIds = selector.players.Where(p => p is Worker).Select(p => p.GetSaveId()).ToList();
            ES3.Save("workers", workerIds);
            foreach (var worker in selector.players.Where(p => p is Worker).Cast<Worker>())
            {
                var key = worker.GetSaveId().ToString();

                ES3.Save($"{key}-pos", worker.gameObject.transform.position, settings);
                ES3.Save($"{key}-data", worker, settings);
            }

            // zombies
            var zombieIds = selector.zombies.Where(p => p is Zombie).Select(p => p.GetSaveId()).ToList();
            ES3.Save("zombies", zombieIds);
            foreach (var zombie in selector.zombies.Where(p => p is Zombie).Cast<Zombie>())
            {
                var key = zombie.GetSaveId().ToString();

                ES3.Save($"{key}-pos", zombie.gameObject.transform.position, settings);
                ES3.Save($"{key}-data", zombie, settings);
            }
        }

        public void Load(string name)
        {
            var path = Path.Combine(Application.persistentDataPath, "Saves", $"{name}.dat");

            // soldiers
            var soldierIds = ES3.Load<List<int>>("soldiers");
            foreach (var key in soldierIds)
            {
                var soldierGo = Instantiate(Gamesystem.Instance.soldierPrefab);
                soldierGo.transform.position = ES3.Load<Vector3>($"{key}-pos");
                ES3.LoadInto($"{key}-data", soldierGo.GetComponent<Soldier>());
            }

            //worker
            var workerIds = ES3.Load<List<int>>("workers");
            foreach (var key in workerIds)
            {
                var workerGo = Instantiate(Gamesystem.Instance.workerPrefab);
                workerGo.transform.position = ES3.Load<Vector3>($"{key}-pos");
                ES3.LoadInto($"{key}-data", workerGo.GetComponent<Worker>());
            }

            // zombies
            var zombieIds = ES3.Load<List<int>>("zombies");
            foreach (var key in zombieIds)
            {
                var zombieGo = Instantiate(Gamesystem.Instance.zombiePrefab);
                zombieGo.transform.position = ES3.Load<Vector3>($"{key}-pos");
                ES3.LoadInto($"{key}-data", zombieGo.GetComponent<Zombie>());
            }
        }
    }
}
