using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Data.Ai.Modules.Other;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Characters.Combat
{
    public class NoCombat : CharacterCombat
    {
        public NoCombat(Character character) : base(character)
        {
        }
        
        public override void InitializeAiModules()
        {
            base.InitializeAiModules();

            var attackClosestModule = new AttackClosestModule(0.1f, true, () => true, true);
            combatModules.Add(attackClosestModule);
            character.Ai.Modules.Add(attackClosestModule);
        }
    }
}
