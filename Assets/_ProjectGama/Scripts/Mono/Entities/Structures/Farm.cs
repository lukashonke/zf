using System.Collections.Generic;
using System.Linq;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    public class Farm : CompositeStructure
    {
        public List<CropField> cropFields = new List<CropField>();
        public List<Oven> ovens = new List<Oven>();
        
        public override void Awake()
        {
            base.Awake();

            cropFields = childStructures.OfType<CropField>().ToList();
            ovens = childStructures.OfType<Oven>().ToList();
        }
    }
}