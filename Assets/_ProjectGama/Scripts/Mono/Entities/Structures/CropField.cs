using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Common;
using Assets._ProjectGama.Scripts.Extensions;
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

        public int wheyAmount = 5;

        public int maxGrowStage = 3;

        public float durationSeed = 3f;
        public float durationGrowToStage2 = 10f;
        public float durationGrowToStage3 = 10f;
        public float durationHarvest = 3f;

        public Worker assignedWorker;
        public long assignedWorkerId;

        public Worker beingWorkedAtBy;
        public long beingWorkedAtById;

        public int populationPoints = 1;

        public override void Awake()
        {
            base.Awake();

            UpdateSprite();
        }

        public override void Start()
        {
            base.Start();

            Gamestatus.Instance.OnCropFieldChange();
        }

        public int GeneratePopulationPoints()
        {
            if (assignedWorker != null) return populationPoints;

            return 0;
        }

        public void Seed()
        {
            growStage = 1;
            UpdateSprite();

            StartCoroutine(GrowCoroutine());
        }

        public virtual List<Entity> Harvest()
        {
            if (growStage != maxGrowStage) return null;

            growStage = 0;
            UpdateSprite();

            List<Entity> res = new List<Entity>();
            var go = Instantiate(Gamesystem.Instance.GetPrefab(PrefabIds.WheatResource), this.GetPosition(), Quaternion.identity)?.gameObject?.GetEntity() as Resource;
            go.amount = wheyAmount;
            res.Add(go);

            return res;
        }

        private IEnumerator GrowCoroutine()
        {
            switch (growStage)
            {
                case 0:
                case 3:
                    yield break;
                case 1:
                    yield return new WaitForSeconds(durationGrowToStage2);
                    break;
                case 2:
                    yield return new WaitForSeconds(durationGrowToStage3);
                    break;
            }

            if (isAlive)
            {
                if (growStage == 1 || growStage == 2)
                {
                    growStage++;
                    UpdateSprite();
                }

                if (growStage < maxGrowStage)
                {
                    StartCoroutine(GrowCoroutine());
                }
            }
        }

        public void SetAssignedWorker(Worker w)
        {
            assignedWorker = w;
        }

        public void SetBeingWorkedAtBy(Worker w)
        {
            beingWorkedAtBy = w;

            Gamestatus.Instance.OnCropFieldChange();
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

        public override bool CanBeHarvested()
        {
            return growStage == maxGrowStage && isAlive;
        }

        public bool CanBeSeeded()
        {
            return growStage == 0 && isAlive;
        }

        public override HarvestType GetHarvestType()
        {
            return HarvestType.Pickup;
        }

        public override float GetHarvestDuration()
        {
            return durationHarvest;
        }

        public float GetSeedDuration()
        {
            return durationSeed;
        }

        public override List<Entity> OnHarvestedPickup(Worker worker)
        {
            return Harvest();
        }
    }
}
