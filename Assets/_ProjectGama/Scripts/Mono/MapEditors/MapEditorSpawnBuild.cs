using System.Linq;
using _ProjectGama.Scripts.Mono.Entities.Structures.Buildings;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.MapEditors
{
    public class MapEditorSpawnBuild
    {
        public static MapEditor MapEditor => Gamesystem.Instance.MapEditor;
        
        public static bool CanUse(BuildMenuItem activeBuildingItem, SpawnBuildEntity spawnEntity, ICanQueueBuild buildQueue)
        {
            return true;
        }

        public static void Handle(BuildMenuItem activeBuildingItem, SpawnBuildEntity spawnEntity, Vector3 mousePositionWorld, ICanQueueBuild buildQueue, bool forceBuild)
        {
            Vector3 targetPos;
            if (spawnEntity.snapToTileCenter)
            {
                var tilemap = Gamesystem.Instance.GroundTilemap;
                var tilePos = tilemap.WorldToCell(mousePositionWorld);

                var newPos = TilemapUtils.TileCenter(tilePos, tilemap);
                targetPos = newPos;
            }
            else
            {
                targetPos = mousePositionWorld;
            }

            if (Input.GetMouseButtonDown(0) || forceBuild)
            {
                if (!CanUse(activeBuildingItem, spawnEntity, buildQueue))
                {
                    return;
                }
                
                if (MapEditor.CanBuildAtPosition(activeBuildingItem, targetPos, false, true))
                {
                    if (MapEditor.CanBuy(activeBuildingItem))
                    {
                        MapEditor.Buy(activeBuildingItem);

                        var spawnAtPos = targetPos;
                        Vector3? moveToPosition = null;

                        var isBuiltByWorker = spawnEntity.prefab.GetEntity()?.builtByWorker ?? false;
                        
                        if (activeBuildingItem.buildDuration > 0 && !isBuiltByWorker)
                        {
                            bool canScheduleBuild = false;

                            var queueSize = buildQueue.GetLimitBuildsQueueCount(activeBuildingItem);

                            if (queueSize == -1 || queueSize > buildQueue.GetScheduledBuildsCount())
                            {
                                canScheduleBuild = true;
                            }
                            
                            if (canScheduleBuild)
                            {
                                buildQueue.AddScheduledBuild(new ScheduledBuild()
                                {
                                    owner = buildQueue,
                                    menuItem = activeBuildingItem,
                                    buildType = activeBuildingItem.spawnAtWarriorPortal ? ScheduledBuildType.Warrior : ScheduledBuildType.Worker
                                });
                            }
                            else
                            {
                                Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough build capacity", false);

                                MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                            }
                            
                        }
                        else
                        {
                            if (activeBuildingItem.spawnAtWarriorPortal && GameobjectHolder.Instance.structures.ContainsKey(typeof(WarriorPortal)))
                            {
                                var spawners = GameobjectHolder.Instance.structures[typeof(WarriorPortal)];

                                if (spawners.Any())
                                {
                                    moveToPosition = targetPos;
                                    spawnAtPos = spawners.First().GetPosition();
                                }
                            }

                            if (activeBuildingItem.spawnAtWorkerPortal && GameobjectHolder.Instance.structures.ContainsKey(typeof(BaseCenter)))
                            {
                                var spawners = GameobjectHolder.Instance.structures[typeof(BaseCenter)];

                                if (spawners.Any())
                                {
                                    moveToPosition = targetPos;
                                    spawnAtPos = spawners.First().GetPosition();
                                }
                            }

                            var go = MapEditor.SpawnObject(spawnAtPos, spawnEntity.prefab, MapEditor.placeholder?.transform.rotation ?? Quaternion.identity, spawnEntity.onSpawnAction, activeBuildingItem);

                            if (!go?.GetEntity()?.PlayOnPlacedByPlayerSound() ?? false)
                            {
                                MasterAudio.PlaySoundAndForget(Gamesystem.References.buildSoundEffect);
                            }

                            if (moveToPosition.HasValue)
                            {
                                go?.GetCharacter()?.SetMoveTarget(() => targetPos, true);
                            }
                        }
                    }
                    else
                    {
                        Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Not enough resources", false);

                        MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                    }
                }
                else
                {
                    Gamesystem.Instance.GamespaceCanvas.AddResourceMessage("Cannot build here", false);
                    MasterAudio.PlaySoundAndForget(Gamesystem.References.cannotBuildHereSoundEffect);
                }
            }
            else if (Input.GetMouseButtonUp(1))
            {
                var overlap = Utils.GetObjectsAtPosition(Utils.GetMousePosition());

                foreach (Collider2D collider2D1 in overlap)
                {
                    var cEntity = collider2D1.gameObject.GetConstructionEntity();
                    if (cEntity != null)
                    {
                        cEntity.Abort(true);
                        if (MapEditor.roomBuildWizard != null)
                        {
                            MapEditor.roomBuildWizard?.RemoveConstructionEntity(cEntity);
                        }
                    }
                }
            }
            else
            {
                if (MapEditor.placeholder == null)
                {
                    MapEditor.placeholder = MapEditor.CreatePlaceholder(spawnEntity.prefab);
                }

                if (spawnEntity.snapToTileCenter)
                {
                    MapEditor.placeholder.transform.position = targetPos;
                }
                else
                {
                    MapEditor.placeholder.transform.position = targetPos;
                }
            }
        }
    }
}