using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scenes.Scripts.Mono.Entities.Environment
{
    public class Tree : NaturalObject
    {
        protected SpriteRenderer sr;

        [ES3NonSerializable] public Sprite[] sprites;

        public int spriteIndex = 0;

        public override void Awake()
        {
            base.Awake();

            if (sprites.Any())
            {
                sr = GetComponent<SpriteRenderer>();
                var random = Random.Range(0, sprites.Length - 1);
                sr.sprite = sprites[random];
                this.spriteIndex = random;
            }
        }
    }
}
