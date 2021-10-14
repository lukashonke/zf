using System;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono
{
    public class ColliderHelper : MonoBehaviour
    {
        Collider2D collider;
        
        public void Start()
        {
            collider = GetComponent<Collider2D>();
        }

        public int GetOverlappingColliders(Collider2D[] buffer, ContactFilter2D filter)
        {
            return Physics2D.OverlapCollider(collider, filter, buffer);
        }
    }
}