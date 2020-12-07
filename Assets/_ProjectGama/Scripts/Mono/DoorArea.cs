using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class DoorArea : MonoBehaviour
    {
        public Door door;

        private void Awake()
        {
            door = GetComponentInChildren<Door>();
        }

        void OnTriggerStay2D(Collider2D collision)
        {
            door.OnTriggerStay2D(collision);
        }

        void OnTriggerExit2D(Collider2D collision)
        {
            door.OnTriggerExit2D(collision);
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            door.OnTriggerEnter2D(collision);
        }
    }
}
