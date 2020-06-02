using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;
using Pathfinding;

namespace Assets.Scenes.Scripts.Mono.Movement
{
    public class CustomAiPathLerp : AILerp
    {
        public override void OnTargetReached()
        {
            base.OnTargetReached();

            this.GetComponent<Character>().OnTargetReached();
        }
    }
}
