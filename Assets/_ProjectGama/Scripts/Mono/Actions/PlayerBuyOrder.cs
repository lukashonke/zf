using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ProjectGama.Scripts.Data;
using Assets._ProjectGama.Scripts.Mono.Building;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Structures;
using Assets._ProjectGama.Scripts.Mono.MapEditors;
using UnityEngine;

namespace Assets._ProjectGama.Scripts.Mono.Actions
{
    public class PlayerBuyOrder : PlayerOrder
    {
        public BuildMenuItem menuItem;

        public override void OnSelect(List<Entity> selectedEntities, int value)
        {
            var source = selectedEntities.FirstOrDefault();
            if (source == null) return;

            if (source is Structure structure)
            {
                if (menuItem.entity is SpawnBuildEntity spawnTile)
                {
                    MapEditorSpawnBuild.Handle(menuItem, spawnTile, source.GetPosition(), structure, true);
                }
                else if (menuItem.entity is UpgradeBuildEntity entityUpgrade)
                {
                    MapEditorUpgradeBuild.Handle(menuItem, entityUpgrade, source.GetPosition(), structure, true);
                }
                else if (menuItem.entity is UnlockBuildEntity entityUnlock)
                {
                    MapEditorUnlockBuild.Handle(menuItem, entityUnlock, source.GetPosition(), structure, true);
                }
                
                Gamesystem.Instance.MapEditor.CheckCanBuy(menuItem);
            }
        }

        public override void OnPointerEnter()
        {
            Gamesystem.Instance.MapEditor.OnBuildItemHoverEnter(actionPlaceholder.buttonGameobject, menuItem);
            
            //actionPlaceholder.buyTooltip.SetActive(true);
        }

        public override void OnPointerExit()
        {
            Gamesystem.Instance.MapEditor.OnBuildItemHoverExit(actionPlaceholder.buttonGameobject, menuItem);
            
            //actionPlaceholder.buyTooltip.SetActive(false);
        }

        public override bool IsVisible(List<Entity> selectedEntities)
        {
            if (menuItem.entity.isVisibleFunc != null && !menuItem.entity.isVisibleFunc(selectedEntities))
            {
                return false;
            }
            
            if (selectedEntities == null || selectedEntities.Count != 1) return false;
            var source = selectedEntities.FirstOrDefault();

            if (source is Structure structure)
            {
                if (menuItem.entity is SpawnBuildEntity spawnTile)
                {
                    MapEditorSpawnBuild.CanUse(menuItem, spawnTile, structure);
                }
                else if (menuItem.entity is UpgradeBuildEntity entityUpgrade)
                {
                    return MapEditorUpgradeBuild.CanUse(menuItem, entityUpgrade, structure);
                }
                else if (menuItem.entity is UnlockBuildEntity entityUnlock)
                {
                    return MapEditorUnlockBuild.CanUse(menuItem, entityUnlock, structure);
                }
            }

            return true;
        }

        public override void Activate()
        {
            base.Activate();
            
            menuItem.SetGameObject(actionPlaceholder.buttonGameobject);
            menuItem.Init();
            
            Gamesystem.Instance.StartCoroutine(RefreshCoroutine());
        }

        public override void OnActivated()
        {
            
        }

        private WaitForSecondsRealtime refreshCoroutineWaiter = new WaitForSecondsRealtime(0.5f);

        private IEnumerator RefreshCoroutine()
        {
            Gamesystem.Instance.MapEditor.CheckCanBuy(menuItem);
            
            while (isBeingDisplayed)
            {
                yield return refreshCoroutineWaiter;

                if (isBeingDisplayed)
                {
                    Gamesystem.Instance.MapEditor.CheckCanBuy(menuItem);
                }
            }
        }

        public override void Deactivate()
        {
            base.Deactivate();
            
            Gamesystem.Instance.MapEditor.ResetBuildVisual(menuItem);
        }
    }
}