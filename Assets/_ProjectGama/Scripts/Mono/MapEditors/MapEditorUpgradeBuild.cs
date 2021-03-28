using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorUpgradeBuild
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;

        public static bool CanUse(BuildMenuItem activeBuildingItem, UpgradeBuildEntity upgrade, ICanQueueBuild buildQueue)
        {
            if (upgrade.upgrade.IsGlobal())
            {
                if (!Gamestatus.Instance.CanAddGlobalUpgrade(upgrade.upgrade))
                {
                    Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Upgrade already purchased.", false);
                    return false;
                }
            }
                
            if (activeBuildingItem.buildDuration > 0)
            {
                if (buildQueue.IsAlreadyScheduled(activeBuildingItem))
                {
                    return false;
                }
            }
                
            if (!buildQueue.CanScheduleBuild(activeBuildingItem))
            {
                return false;
            }

            if (buildQueue is Entity entity)
            {
                if (!upgrade.upgrade.CanApply(entity))
                {
                    return false;
                }
            }

            return true;
        }

        public static void Handle(BuildMenuItem activeBuildingItem, UpgradeBuildEntity upgrade, Vector3 mousePositionWorld, ICanQueueBuild buildQueue, bool forceBuild)
        {
            if (Input.GetMouseButtonDown(0) || forceBuild)
            {
                if (!CanUse(activeBuildingItem, upgrade, buildQueue))
                {
                    return;
                }
                
                if (MapEditor.CanBuy(activeBuildingItem))
                {
                    MapEditor.Buy(activeBuildingItem);

                    if (activeBuildingItem.buildDuration > 0)
                    {
                        bool canScheduleBuild = false;

                        if (buildQueue.GetLimitBuildsQueueCount(activeBuildingItem) > buildQueue.GetScheduledBuildsCount())
                        {
                            canScheduleBuild = true;
                        }
                        
                        if (canScheduleBuild)
                        {
                            buildQueue.AddScheduledBuild(new ScheduledBuild()
                            {
                                owner = buildQueue,
                                menuItem = activeBuildingItem,
                                buildType = ScheduledBuildType.Upgrade
                            });
                        }
                        else
                        {
                            Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough recruit capacity", false);

                            MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                        }
                    }
                    else
                    {
                        buildQueue.Spawn(ScheduledBuildType.Upgrade, activeBuildingItem);

                        MasterAudio.PlaySoundAndForget(Gamesystem.References.buildSoundEffect);
                    }
                }
                else
                {
                    Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough resources", false);

                    MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                }
            }
        }
    }
}