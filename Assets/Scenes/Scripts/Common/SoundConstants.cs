using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TDGP;

namespace Assets.Scenes.Scripts.Common
{
    public static class SoundConstants
    {
        public const int Shot = 150; // vystrel cca 150db - muze byt ztlumen tlumicem, jinou munici, atd.

        public const int RegularHearingZombieThreshold = 50; // shot -> 16tiles
        public const int WellHearingZombieThreshold = 30; // shot -> 28 tiles
    }
}
