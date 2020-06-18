using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scenes.Scripts.Mono
{
    public class MenuHandler : MonoBehaviour
    {
        public void OnLevelSelect(int level)
        {
            switch (level)
            {
                case 0:
                    SceneManager.LoadScene(1, LoadSceneMode.Single);
                    break;
                case 1:
                    SceneManager.LoadScene(2, LoadSceneMode.Single);
                    break;
                case 2:
                    throw new Exception("neexistuje tento level " + level);
            }
        }
    }
}
