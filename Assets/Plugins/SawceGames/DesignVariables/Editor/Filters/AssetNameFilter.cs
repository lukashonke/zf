using static SawceGames.DesignVariables.Util.StringUtil;

namespace SawceGames.DesignVariables.Filters
{
    /// <summary>
    /// Used for filtering out search items.
    /// Returns true if the DesignVariableField main asset string contains the filter.
    /// Considers the case sensitive variable.
    /// </summary>
    public class AssetNameFilter : IVariableFilter
    {
        public bool Apply(DesignVariableField field, string filter, bool caseSensitive)
        {
            var fMainAsset = field.mainAsset ?? "";

            return CaseSensitiveContains(fMainAsset, filter, caseSensitive);
        }
    }
}