using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets._ProjectGama.Scripts.Common.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.All, AllowMultiple = true)]  
    public class StoreReferenceUsingAttribute : Attribute
    {
        public string referencePropertyName;

        public StoreReferenceUsingAttribute(string referencePropertyName)
        {
            this.referencePropertyName = referencePropertyName;
        }
    }
}
