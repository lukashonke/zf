namespace Assets._ProjectGama.Scripts.Common
{
    public static class PathfindingConstants
    {
        public const uint PenaltyPerClaimedNode = 100;
        public const uint PenaltyReducePerClaimed = 100 * 10;

        public const int penaltyPerDeadBody = 250;

        public const int corpsesCountBeforeUnwalkable = 10;

        public const float maxDistanceToClaimNode2 = 6 * 6f;

        public const int unwalkableWallLayer = 2;
        public const int walkableWallLayer = 7;
        public const int stairsLayer = 8;

        public const int defaultWallPenalty = 20000;

        public const int defaultTilePenalty = 2000;
    }
}
