using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets.Scenes.Scripts.Common;

namespace Assets.Scenes.Scripts.Mono.Building
{
    public class ItemCost
    {
        public GameResource resource;
        public int ammount;

        public ItemCost(GameResource resource, int ammount)
        {
            this.resource = resource;
            this.ammount = ammount;
        }
    }
}
