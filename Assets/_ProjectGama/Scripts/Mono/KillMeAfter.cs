using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Projectiles;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class KillMeAfter : MonoBehaviour
    {
        public float delay = 0f;
        public void Start()
        {
            StartCoroutine(KillCoroutine());
        }

        public IEnumerator KillCoroutine()
        {
            yield return new WaitForSeconds(delay);

            var entity = this.gameObject.GetComponent<Entity>();

            if (entity != null)
            {
                entity.ReceiveDamage(1000000000, null, false, transform.position, AttackType.Magic);
            }
        }
    }
}
