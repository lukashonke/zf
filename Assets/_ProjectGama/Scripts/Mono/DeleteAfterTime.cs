using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class DeleteAfterTime : MonoBehaviour
    {
        public float deleteAfter = 1f;

        public void Start()
        {
            StartCoroutine(DeleteCoroutine());
        }

        public IEnumerator DeleteCoroutine()
        {
            yield return new WaitForSeconds(deleteAfter);

            Destroy(this.gameObject);
        }
    }
}
