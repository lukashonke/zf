using System.IO;
using Assets.Scenes.Scripts.Gamesettings;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using UnityEditor;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono
{
    /// <summary>
    /// load configurable data
    /// </summary>
    public class Gamesettings: MonoBehaviour
    {
        public static Gamesettings Instance;

        public Settings settings;

        void OnEnable()
        {
            Load();
        }

        void Awake()
        {
            Instance = this;
        }

        public void Load()
        {
            var path = Path.Combine(Application.persistentDataPath, "settings.json");

            if (!File.Exists(path))
            {
                var defaultSettings = new Settings
                {
                    pathfinding = new PathfindingSettings(),
                    possessed = new PossessedSettings(),
                    soldier = new SoldierSettings(),
                    zombie = new ZombieSettings()
                };

                var json = JsonUtility.ToJson(defaultSettings);

                File.WriteAllText(path, json);
            }

            var t = File.ReadAllText(path);

            this.settings = (Settings) JsonUtility.FromJson(t, typeof(Settings));

            ApplySettings(this.settings);
        }

        private void ApplySettings(Settings s)
        {
            GameObject go;
            string path;

            path = "Assets/Scenes/Resources/Prefabs/Enemies/Zombie/Zombie.prefab";
            go = PrefabUtility.LoadPrefabContents(path);
            var zombie = go.GetComponent<Zombie>();

            zombie.hp = s.zombie.hp;
            zombie.moveSpeed = s.zombie.moveSpeed;
            //TODO map values

            PrefabUtility.SaveAsPrefabAsset(go, path);
            PrefabUtility.UnloadPrefabContents(go);

            //TODO continue
        }
    }
}
