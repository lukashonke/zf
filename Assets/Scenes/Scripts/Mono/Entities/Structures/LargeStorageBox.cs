using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scenes.Scripts.Mono.Entities.Structures
{
    public class LargeStorageBox : StorageBox
    {
        public LargeStorageBox()
        {
            width = 2;
        }

        public override int GetCapacity()
        {
            return 200;
        }
    }
}
