using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class MenuHandler : MonoBehaviour
    {
        // By scene name, not build index, so reordering the build scene list cannot break the menu.
        public void LoadLevel(string sceneName)
        {
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
    }
}
