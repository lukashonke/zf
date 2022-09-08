using _ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Extensions
{
    public static class GameobjectExtensions
    {
        /// <summary>
        /// return Entity object in the gameobject or any of its children
        /// </summary>
        public static Entity GetEntity(this GameObject obj)
        {
            return obj.GetComponentInChildren<Entity>();
        }

        public static Entity GetEntityIncludeParent(this GameObject obj)
        {
            var ret = obj.GetComponentInChildren<Entity>();
            if (ret == null && obj.transform.parent != null)
                ret = obj.transform.parent.gameObject.GetComponent<Entity>();
            return ret;
        }

        public static Room GetRoom(this GameObject obj)
        {
            return obj.GetComponentInChildren<Room>();
        }

        public static Projectile GetProjectile(this GameObject obj)
        {
            return obj.GetComponentInChildren<Projectile>();
        }

        /// <summary>
        /// return Player object in the gameobject or any of its children
        /// </summary>
        public static Player GetPlayer(this GameObject obj)
        {
            return obj.GetComponentInChildren<Player>();
        }

        /// <summary>
        /// return Entity object in the collider's gameobject or any of its children
        /// </summary>
        public static Entity GetEntity(this Collider2D coll)
        {
            if (coll == null || coll.gameObject == null) return null;
            return coll.gameObject.GetEntity();
        }

        public static ConstructionEntity GetConstructionEntity(this GameObject obj)
        {
            return obj.GetComponentInChildren<ConstructionEntity>();
        }

        public static ConstructionEntity GetConstructionEntity(this Collider2D coll)
        {
            if (coll == null || coll.gameObject == null) return null;
            return coll.gameObject.GetComponentInChildren<ConstructionEntity>();
        }

        /// <summary>
        /// return Character object in the gameobject or any of its children
        /// </summary>
        public static Character GetCharacter(this GameObject obj)
        {
            return obj.GetComponentInChildren<Character>();
        }

        public static Character GetCharacterIncludeParent(this GameObject obj)
        {
            var ret = obj.GetComponentInChildren<Character>();
            if (ret == null && obj.transform.parent != null)
                ret = obj.transform.parent.gameObject.GetComponent<Character>();
            return ret;
        }

        /// <summary>
        /// return Zombie object in the gameobject or any of its children
        /// </summary>
        public static Zombie GetZombie(this GameObject obj)
        {
            return obj.GetComponentInChildren<Zombie>();
        }

        /// <summary>
        /// return Structure object in the gameobject or any of its children
        /// </summary>
        public static Structure GetStructure(this GameObject obj)
        {
            return obj.GetComponentInChildren<Structure>();
        }

        public static Wall GetWall(this GameObject obj)
        {
            return obj.GetComponentInChildren<Wall>();
        }
    }
}
