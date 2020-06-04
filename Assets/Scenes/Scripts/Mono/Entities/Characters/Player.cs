using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scenes.Scripts.Mono.Entities.Characters
{
    public class Player : Character
    {
        public SoldierStatus status;
        public float panicChancePerSingleZombie = 5f;
        public float fastRetreatChance = 100f;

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
    }
}
