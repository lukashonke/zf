using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    public class AmmoBox : Structure
    {
        public AmmoBox()
        {
            width = 2;
        }

        public override bool HasBoundsBox()
        {
            return false;
        }
    }
}
