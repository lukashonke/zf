namespace Assets._ProjectGama.Scripts.Mono.Storages
{
    /// <summary>
    /// info about type of zombie that can be stored.
    /// whether such corpse type is autosold and how much earned for one sold corpse, etc.
    /// </summary>
    public class ZombieCorpseMetadata
    {
        public bool autosell;
        public AutosellPolicy policy;

        public int corpseSellPrice;

        public int extractEssenceAmount = 1;
        public float extractEssenceDuration = 1f;
    }
}