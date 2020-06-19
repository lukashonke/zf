using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono;
using Assets.Scenes.Scripts.Mono.Entities;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Assets.Scenes.Scripts.Mono.Entities.Structures;
using UnityEngine;

namespace Assets.Scenes.Scripts.Extensions
{
    public static class GameobjectExtensions
    {
        public static Entity GetEntity(this GameObject obj)
        {
            return obj.GetComponentInChildren<Entity>();
        }

        public static Entity GetEntity(this Collider2D coll)
        {
            if (coll == null || coll.gameObject == null) return null;
            return coll.gameObject.GetEntity();
        }

        public static Character GetCharacter(this GameObject obj)
        {
            return obj.GetComponent<Character>();
        }

        public static Zombie GetZombie(this GameObject obj)
        {
            return obj.GetComponent<Zombie>();
        }

        public static Structure GetStructure(this GameObject obj)
        {
            return obj.GetComponent<Structure>();
        }

        /*public static Character GetMono(this GameObject obj)
        {
            return obj.GetComponent<Character>();
        }*/
    }
}
