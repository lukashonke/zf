using System;

namespace SawceGames.DesignVariables {

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Class)]
    public class DesignVariable : Attribute
    {
        public string[] Tags { get; }

        public DesignVariable()
        {}

        public DesignVariable(params string[] tags)
        {
            Tags = tags;
        }
    }
    
}