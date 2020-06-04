using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Mono.Entities.Characters;

namespace Assets.Scenes.Scripts.Data.Ai.Work
{
    public interface IWork
    {
        void Release(Character owner);
        void Assign(Character owner);
    }
}
