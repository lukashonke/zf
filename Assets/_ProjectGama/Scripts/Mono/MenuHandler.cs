using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class MenuHandler : MonoBehaviour
    {
        static bool commandLineLevelLoaded;

        // `-level <scene name>` skips the menu once per run, e.g. to run a level in a player build without input.
        void Start()
        {
            var args = System.Environment.GetCommandLineArgs();
            var i = System.Array.IndexOf(args, "-level");
            if (commandLineLevelLoaded || i < 0 || i + 1 >= args.Length) return;
            commandLineLevelLoaded = true;
            LoadLevel(args[i + 1]);
        }

        // By scene name, not build index, so reordering the build scene list cannot break the menu.
        public void LoadLevel(string sceneName)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
    }
}
