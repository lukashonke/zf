using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public class Player : Character
    {
        public SoldierStatus status;
        public float panicChancePerSingleZombie = 5f;
        public float fastRetreatChance = 100f;

        public override void RestoreReferences()
        {
            base.RestoreReferences();

            RecalculateMovementSpeed();
        }

        public void SetSoldierStatus(SoldierStatus status)
        {
            if (isAlive)
            {
                this.status = status;

                OnStatusChange(status);
            }
        }

        public virtual void OnStatusChange(SoldierStatus status)
        {
            if (status == SoldierStatus.Panic)
            {
                currentMovementBoost = 0.6f;
                RecalculateMovementSpeed();
            }
            else if (status == SoldierStatus.FastRetreat)
            {
                currentMovementBoost = 0.5f;
                RecalculateMovementSpeed();
            }
            else
            {
                currentMovementBoost = 0;
                RecalculateMovementSpeed();
            }
        }

        public override bool IsClaimingPath()
        {
            return true;
        }

        public override void RegisterObject(GameObject prefab)
        {
            Gamesystem.Instance.GameobjectSelector.players.Add(this);
        }

        public override void UnregisterObject()
        {
            Gamesystem.Instance.GameobjectSelector.players.Remove(this);
        }
    }
}
