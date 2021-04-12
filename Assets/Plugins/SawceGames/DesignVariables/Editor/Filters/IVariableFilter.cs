namespace SawceGames.DesignVariables.Filters
{
    public interface IVariableFilter
    {
        /// <summary>
        /// Returns true if the field should be show (if the filter passes).
        /// Returns false if the field should be removed from the results (filter fails).
        /// </summary>
        /// <param name="field"></param>
        /// <param name="filter"></param>
        /// <param name="caseSensitive"></param>
        /// <returns></returns>
        bool Apply(DesignVariableField field, string filter, bool caseSensitive);
    }
}