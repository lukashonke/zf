namespace SawceGames.DesignVariables.Util
{
    public static class StringUtil
    {
        /// <summary>
        /// Returns true if a contains b.
        /// If case sensitive is set, then it is a case sensitive check.
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="caseSensitive"></param>
        /// <returns></returns>
        public static bool CaseSensitiveContains(string a, string b, bool caseSensitive)
        {
            if (a == null) return false;

            if (b == null) return false;
            
            return caseSensitive ?
                a.Contains(b) :
                a.ToLower().Contains(b.ToLower());
        }
    }
}