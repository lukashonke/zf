using System.Linq;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using UnityEngine;
using Assets._ProjectGama.Scripts.Common;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorUnlockBuild
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;

        public static bool CanUse(BuildMenuItem activeBuildingItem, UnlockBuildEntity upgrade, ICanQueueBuild buildQueue)
        {
            if (upgrade.unlocked.All(u => !Gamestatus.Instance.IsLocked(u)))
            {
                return false;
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

            return true;
        }

        public static void Handle(BuildMenuItem activeBuildingItem, UnlockBuildEntity upgrade, Vector3 mousePositionWorld, ICanQueueBuild buildQueue, bool forceBuild)
        {
            if (GameInput.LeftButton.WasPressedThisFrame() || forceBuild)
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
                                buildType = ScheduledBuildType.Unlock
                            });
                        }
                        else
                        {
                            Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enought build capacity", false);

                            MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                        }
                    }
                    else
                    {
                        buildQueue.Spawn(ScheduledBuildType.Unlock, activeBuildingItem);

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