namespace SawceGames.DesignVariables.Filters
{
    public static class FilterSetup
    {
        public static void Prepare(VariablesListing listing)
        {
            listing.AddFilter(new AssetNameFilter());
            listing.AddFilter(new AssetParentFilter());
            listing.AddFilter(new DeclaringTypeFilter());
            listing.AddFilter(new MemberNameFilter());
            listing.AddFilter(new TagsFilter());
        }
    }
}