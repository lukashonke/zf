using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets._ProjectGama.Scripts.Common
{
    public static class Constants
    {
        public const float timeScaleStart = 1f;

        public static bool InstantBuild = false;

        public const bool ShowDebugState = true;

        public const int aiOrchestratorFps = 30;
        public const float aiOrchestratorWaitInOneSecond = 1000f / (float) aiOrchestratorFps / 1000f;

        public const int aiEntityFps = 30;
        public const float aiEntityWaitInOneSecond = 1000f / (float) aiEntityFps / 1000f;

        public const float hoverSelectorTickInterval = 0.3f;

        public const int buildDiagonalPenalty = 2;
        public const int buildDistance2Penalty = 4;

        public const float collisionDamageMultiplier = 2f;

        public const bool cctvSpotUsingRaycast = false;

        public const int activityPointsPerSecond = 1;

        public const float automaticConstructionSpeedMul = 0.25f;

        public const float hitResourceBecomeTransparentMinDuration = 3f;
    }
}
