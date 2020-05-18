using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities;
using UnityEngine;

namespace Assets.Scenes.Scripts.Extensions
{
    public static class GameobjectExtensions
    {
        public static Entity GetEntity(this GameObject obj)
        {
            return obj.GetComponent<Entity>();
        }

        /*public static Character GetMono(this GameObject obj)
        {
            return obj.GetComponent<Character>();
        }*/
    }
}
