using System.Collections.Generic;

namespace Assets._ProjectGama.Scripts.Mono.Entities.Structures
{
    public abstract class CompositeStructure : Structure
    {
        public Structure[] childStructures;
        
        public override void Awake()
        {
            base.Awake();

            childStructures = GetComponentsInChildren<Structure>();
        }
    }
}