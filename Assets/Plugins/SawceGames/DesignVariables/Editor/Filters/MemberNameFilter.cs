using System.Linq;
using System.Reflection;

using static SawceGames.DesignVariables.Util.StringUtil;

namespace SawceGames.DesignVariables.Filters
{
    public class MemberNameFilter : IVariableFilter
    {
        public bool Apply(DesignVariableField field, string filter, bool caseSensitive)
        {
            return field.members.Any(m => SearchCheckMemberName(m, filter, caseSensitive));
        }
        
        /// <summary>
        /// Used for filtering out search items.
        /// Returns true if the member info name contains the filter.
        /// Considers the case sensitive variable.
        /// </summary>
        /// <param name="m"></param>
        /// <param name="filter"></param>
        /// <param name="caseSensitive"></param>
        /// <returns></returns>
        private static bool SearchCheckMemberName(MemberInfo m, string filter, bool caseSensitive)
        {
            return CaseSensitiveContains(m.Name, filter, caseSensitive);
        }
    }
}