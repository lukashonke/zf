using static SawceGames.DesignVariables.Util.StringUtil;

namespace SawceGames.DesignVariables.Filters
{
    /// <summary>
    /// Used for filtering out search items.
    /// Returns true if the DesignVariableField parent instance object name contains the filter.
    /// Considers the case sensitive variable.
    /// </summary>
    public class AssetParentFilter : IVariableFilter
    {
        public bool Apply(DesignVariableField field, string filter, bool caseSensitive)
        {
            return field.parentInstance != null && 
                   CaseSensitiveContains(field.parentInstance.name, filter, caseSensitive);
        }
    }
}