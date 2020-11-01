using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Extensions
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
    }
}
