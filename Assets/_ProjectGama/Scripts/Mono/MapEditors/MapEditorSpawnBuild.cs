using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _ProjectGama.Scripts.Mono.Entities.Structures.Buildings;
using Assets._ProjectGama.Scripts.Common;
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

        private static IEnumerator HandleAsCoroutine(BuildMenuItem activeBuildingItem, SpawnBuildEntity spawnEntity, Vector3 mousePositionWorld, ICanQueueBuild buildQueue, bool forceBuild)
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

            if (GameInput.LeftButton.WasPressedThisFrame() || forceBuild)
            {
                if (!CanUse(activeBuildingItem, spawnEntity, buildQueue))
                {
                    yield break;
                }
                
                if (activeBuildingItem.placeWallBelowItem != null)
                {
                    //TODO return if success
                    MapEditorTiledBuild.Handle(activeBuildingItem.placeWallBelowItem,
                        (TiledBuildEntity) activeBuildingItem.placeWallBelowItem.entity, targetPos, true);

                    yield return null;
                    yield return null;
                }
                
                if (MapEditor.CanBuildAtPosition(activeBuildingItem, targetPos, false, true, builder: buildQueue))
                {
                    if (MapEditor.CanBuy(activeBuildingItem))
                    {
                        MapEditor.Buy(activeBuildingItem);

                        var spawnAtPos = targetPos;
                        Vector3? moveToPosition = null;

                        var isBuiltByWorker = spawnEntity.prefab.GetEntity()?.builtByWorker ?? false;
                        
                        if (activeBuildingItem.buildDuration > 0 && !isBuiltByWorker && activeBuildingItem.id != PrefabIds.AdminPlaceholder)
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

                            var go = MapEditor.SpawnObject(spawnAtPos, spawnEntity.prefab, MapEditor.placeholder?.transform.rotation ?? Quaternion.identity, spawnEntity.OnSpawned, activeBuildingItem);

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
            else if (GameInput.RightButton.WasReleasedThisFrame())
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
                    
                    if (activeBuildingItem.placeWallBelowItem != null)
                    {
                        MapEditor.placeholders = new Dictionary<Vector3, GameObject>();
                        MapEditor.placeholders.Add(targetPos, MapEditor.CreatePlaceholder((activeBuildingItem.placeWallBelowItem.entity as TiledBuildEntity).prefab));
                    }
                }

                if (spawnEntity.snapToTileCenter)
                {
                    MapEditor.placeholder.transform.position = targetPos;
                    
                    if (MapEditor.placeholders != null)
                    {
                        foreach (var p in MapEditor.placeholders.Values)
                        {
                            p.transform.position = targetPos;
                        }
                    }
                }
                else
                {
                    MapEditor.placeholder.transform.position = targetPos;

                    if (MapEditor.placeholders != null)
                    {
                        foreach (var p in MapEditor.placeholders.Values)
                        {
                            p.transform.position = targetPos;
                        }
                    }
                }
            }
        }

        public static void Handle(BuildMenuItem activeBuildingItem, SpawnBuildEntity spawnEntity, Vector3 mousePositionWorld, ICanQueueBuild buildQueue, bool forceBuild)
        {
            Gamesystem.Instance.StartCoroutine(HandleAsCoroutine(activeBuildingItem, spawnEntity, mousePositionWorld, buildQueue, forceBuild));
        }
    }
}