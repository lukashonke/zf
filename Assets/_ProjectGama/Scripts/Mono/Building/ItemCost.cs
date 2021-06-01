using System;
using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Mono.Building
{
    [Serializable]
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
