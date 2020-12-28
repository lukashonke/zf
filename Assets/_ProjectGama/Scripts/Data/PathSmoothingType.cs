using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets._ProjectGama.Scripts.Data
{
    public enum PathSmoothingType
    {
        Default, // default = find tiles and smooth them
        Raycast, // if can see target, go directly at him
    }
}
