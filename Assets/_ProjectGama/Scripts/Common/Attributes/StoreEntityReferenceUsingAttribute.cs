using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Mono.Entities;

namespace Assets._ProjectGama.Scripts.Common.Attributes
{
    /// <summary>
    /// Used in GameSaver to save and restore references to entities
    /// </summary>
    [System.AttributeUsage(System.AttributeTargets.All, AllowMultiple = true)]  
    public class StoreEntityReferenceUsingAttribute : Attribute
    {
        public string referencePropertyName;

        public StoreEntityReferenceUsingAttribute(string referencePropertyName)
        {
            this.referencePropertyName = referencePropertyName;
        }
    }
}
