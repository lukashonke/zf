using System.Collections.Generic;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public interface ICanQueueBuild
    {
        void AddScheduledBuild(ScheduledBuild build);

        List<ScheduledBuild> GetScheduledBuilds();
        
        List<ScheduledBuild> GetInProgressBuilds();

        void OnSelectedByPlayer(bool selected);

        bool BuildQueueDisplayNotifications();

        bool IsAlreadyScheduled(BuildMenuItem item);

        bool CanScheduleBuild(BuildMenuItem item);

        int GetScheduledBuildsCount();
        
        void UpdateInProgressBuilds();

        int GetLimitBuildsQueueCount(BuildMenuItem type);

        int GetLimitBuildsInProgressCount(BuildMenuItem type);

        bool Spawn(ScheduledBuildType buildType, BuildMenuItem item);
    }
}