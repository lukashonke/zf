namespace Assets._ProjectGama.Scripts.Mono.Storages
{
    /// <summary>
    /// define what happens with stored zombies. 
    /// </summary>
    public enum AutosellPolicy 
    {
        SellAll, // sell all stored zombie corpse
        Keep5, // keep 5, sell rest
        Keep10, // keep 10, sell rest
        Keep100 // keep 100, sell rest
    }
}