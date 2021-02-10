using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Mono;
using DebuggingEssentials;
using FoW;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Common
{
    public class FowUnmask
    {
        public FogOfWarDrawer.DrawInfo fowDrawInfo;

        public static FowUnmask Create(GameObject gameObject, int sizeX, int sizeY)
        {
            return new FowUnmask
            {
                fowDrawInfo = Gamesystem.Instance.FogOfWar.CreateFogOfWarDrawInfoForGameobject(gameObject, sizeX, sizeY)
            };
        }
    }
}
