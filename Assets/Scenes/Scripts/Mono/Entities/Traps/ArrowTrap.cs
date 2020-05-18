using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Data.Ai;
using Assets.Scenes.Scripts.Data.Ai.Modules;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Projectiles;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Traps
{
    public class ArrowTrap : Trap, ICanFire
    {
        public GameObject arrow;

        public ArrowTrap()
        {
            Ai = new BaseAi();
            Ai.Modules = new List<AiModule>();
            Ai.Modules.Add(new FireInIntervalModule());
        }

        public override void Start()
        {
            base.Start();
        }

        public void Fire()
        {
            var arrowInstance = Instantiate(arrow, this.transform.position, this.transform.rotation);

            var heading = GetForwardVector(Random.Range(-5, 5));

            var rb = arrowInstance.GetComponent<Rigidbody2D>();
            var arrowCollider = arrowInstance.GetComponent<Collider2D>();
            var projectile = arrowInstance.GetComponent<Projectile>();

            projectile.Team = this.Team;
            projectile.owner = this.gameObject;

            Physics2D.IgnoreCollision(arrowCollider, this.GetComponent<Collider2D>());
            if (parentEntity != null)
            {
                Physics2D.IgnoreCollision(arrowCollider, this.parentEntity.GetComponent<Collider2D>());
            }

            rb.velocity = heading * projectile.speed;
        }
    }
}
