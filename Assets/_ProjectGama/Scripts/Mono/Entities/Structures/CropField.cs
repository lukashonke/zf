using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Item;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.TestTools;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    [JsonObject(MemberSerialization.OptIn)]
    public class CropField : Structure
    {
        [JsonProperty] public int growStage = 0;

        public int maxGrowStage = 3;

        public override void Awake()
        {
            base.Awake();

            UpdateSprite();
        }

        public void UpdateSprite()
        {
            var sprite = Gamesystem.Instance.visualSettings.cropFieldSpritesByGrowStage[growStage];
            GetComponent<SpriteRenderer>().sprite = sprite;
        }

        public override void SaveReferences()
        {
            base.SaveReferences();
        }

        public override void RestoreReferences()
        {
            base.RestoreReferences();
        }
    }
}
