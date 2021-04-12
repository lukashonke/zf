using System.Linq;
using System.Reflection;

using static SawceGames.DesignVariables.Util.StringUtil;

namespace SawceGames.DesignVariables.Filters
{
    public class DeclaringTypeFilter : IVariableFilter
    {
        public bool Apply(DesignVariableField field, string filter, bool caseSensitive)
        {
            return field.members.Any(info => SearchCheckMemberDeclaringType(info, filter, caseSensitive));
        }
        
        /// <summary>
        /// Used for filtering out search items.
        /// Returns true if the member info declaring type name contains the filter.
        /// Considers the case sensitive variable.
        /// </summary>
        /// <param name="m"></param>
        /// <param name="filter"></param>
        /// <param name="caseSensitive"></param>
        /// <returns></returns>
        private static bool SearchCheckMemberDeclaringType(MemberInfo m, string filter, bool caseSensitive)
        {
            return m.DeclaringType != null &&
                   CaseSensitiveContains(m.DeclaringType.Name, filter, caseSensitive);
        }
    }
}