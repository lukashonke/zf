namespace SawceGames.DesignVariables.SavedSearches
{
    public struct FilterSettings
    {
        public string filterString;
        public bool caseSensitive;
        public bool filterWithDesignTags;
        public bool filterPropertyNames;
        
        public override bool Equals(object obj)
        {
            return obj is FilterSettings other && Equals(other);
        }

        public bool Equals(FilterSettings other)
        {
            return filterString == other.filterString && 
                   caseSensitive == other.caseSensitive && 
                   filterWithDesignTags == other.filterWithDesignTags &&
                   filterPropertyNames == other.filterPropertyNames;
        }

        public string AsCaption()
        {
            return $"{filterString}" +
                   $"{(caseSensitive ? " [cs]" : "")}" +
                   $"{(filterWithDesignTags ? " [dt]" : "")}" +
                   $"{(filterPropertyNames ? " [fm]" : "")}";
        }
        
        public override int GetHashCode() 
        {
            unchecked
            {
                // ReSharper disable NonReadonlyMemberInGetHashCode
                var hashCode = (filterString != null ? filterString.GetHashCode() : 0);
                hashCode = (hashCode * 397) ^ caseSensitive.GetHashCode();
                hashCode = (hashCode * 397) ^ filterWithDesignTags.GetHashCode();
                hashCode = (hashCode * 397) ^ filterPropertyNames.GetHashCode();
                return hashCode;
            }
        }
    }
}