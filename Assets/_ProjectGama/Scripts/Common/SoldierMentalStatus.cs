namespace Assets._ProjectGama.Scripts.Common
{
    public enum SoldierMentalStatus
    {
        None,

        // backing away from target, slowly, still rotated towards it - still shooting or fighting
        Retreat,

        // running away quickly, rotated in the direction of running (not shooting)
        FastRetreat,

        // uncontrollable by player, trying to get away from target desperately
        Panic
    }
}
