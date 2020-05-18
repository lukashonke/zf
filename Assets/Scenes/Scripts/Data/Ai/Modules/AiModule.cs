using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Ai.Modules
{
    public abstract class AiModule
    {
        public abstract void OnStart(Character character, BaseAi characterAi);

        public abstract void OnUpdate(Character character, BaseAi characterAi);
    }
}
