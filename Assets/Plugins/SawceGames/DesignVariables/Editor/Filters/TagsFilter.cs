using System.Linq;

using static SawceGames.DesignVariables.Util.StringUtil;

namespace SawceGames.DesignVariables.Filters
{
    public class TagsFilter : IVariableFilter
    {
        public bool Apply(DesignVariableField field, string filter, bool caseSensitive)
        {
            return field.tags != null &&
                   field.tags.Any(tag => SearchCheckTags(tag, filter, caseSensitive));
        }

        /// <summary>
        /// Used for filtering out search items.
        /// Returns true if the any tags string in the tags set contains the filter.
        /// Considers the case sensitive variable.
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="filter"></param>
        /// <param name="caseSensitive"></param>
        /// <returns></returns>
        private static bool SearchCheckTags(string tag, string filter, bool caseSensitive)
        {
            return CaseSensitiveContains(tag, filter, caseSensitive);
        }
    }
}