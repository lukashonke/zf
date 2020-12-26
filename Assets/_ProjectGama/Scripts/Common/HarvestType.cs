using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets._ProjectGama.Scripts.Common
{
    public enum HarvestType
    {
        Unknown,
        Destroy, // znici uplne aby ziskal zdroje
        HitToGainResource, // nici postupne, aby ziskaval zdroje (napr. skala postupne dava zdroje, nez uplne zmizi)
        Pickup // neznici, jen z nej neco "vezme"
    }
}
