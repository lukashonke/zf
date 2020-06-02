using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Interfaces;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Ai.Modules.Sensor
{
    public class ScanInFrontModule : AiModule
    {
        public ScanInFrontModule(ref float updateInterval) : base(ref updateInterval)
        {
        }

        public override void OnStart(Character character, BaseAi characterAi)
        {
        }

        public override void OnUpdate(Character character, BaseAi characterAi)
        {
        }

        public void SetIsTriggered(Character character, bool val)
        {
            /*if (character is ITriggerable)
            {
                ((ITriggerable) character).IsTriggered = val;
            }*/
        }
    }
}
