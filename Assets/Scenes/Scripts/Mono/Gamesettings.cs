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

            zombie.Hp = s.zombie.hp;
            zombie.moveSpeed = s.zombie.speed;

            PrefabUtility.SaveAsPrefabAsset(go, path);
            PrefabUtility.UnloadPrefabContents(go);

            //TODO continue
        }
    }
}
