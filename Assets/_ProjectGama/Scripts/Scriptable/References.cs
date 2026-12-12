using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assets._ProjectGama.Scripts.Extensions;
using Assets._ProjectGama.Scripts.Mono;
using Assets._ProjectGama.Scripts.Mono.Entities;
using Assets._ProjectGama.Scripts.Mono.Entities.Characters;
using Assets._ProjectGama.Scripts.Mono.Entities.Traps;
using Assets._ProjectGama.Scripts.Mono.Rooms;
using Assets._ProjectGama.Scripts.Util;
using DarkTonic.MasterAudio;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "References Settings", menuName = "Gama/Configuration/References Settings")]
    public class References : ScriptableObject
    {
        public Sprite genericIcon;

        public Sprite rotateLeftIcon;
        public Sprite rotateRightIcon;
        public Sprite killIcon;
        public Sprite deleteIcon;
        public Sprite openIcon;
        public Sprite closeIcon;
        public Sprite autoOpenIcon;
        public Sprite changeTriggerIcon;
        public Sprite enableDisableIcon;

        public Sprite resourceMoneyIcon;
        public Sprite resourceWoodIcon;
        public Sprite resourceFoodIcon;
        public Sprite resourceDemonEssenceIcon;
        public Sprite resourceWheatIcon;
        public Sprite resourceCorpseIcon;
        public Sprite resourceStoneIcon;
        public Sprite resourceExplosiumIcon;
        public Sprite resourceIronIcon;
        public Sprite resourceArrowsIcon;
        public Sprite resourceStoneBulletIcon;
        public Sprite resourcePiercingArrowsIcon;
        public Sprite resourcePiercingStoneBulletIcon;
        public Sprite resourceShotgunAmmoIcon;

        public Sprite resourceLockedIcon;
        public Sprite resourceCheckIcon;
        public Sprite resourceUpgrade1Icon;
        public Sprite resourceUpgrade2Icon;
        public Sprite resourceUpgrade3Icon;

        public Sprite zombieDeadBodyIcon;

        public Sprite orderAiFireIcon;
        public Sprite orderAutoFireIcon;
        public Sprite orderBurstFireIcon;
        public Sprite orderContinueWorkIcon;
        public Sprite orderStopIcon;
        public Sprite orderGuardIcon;
        public Sprite orderHoldFireIcon;
        public Sprite orderPauseWorkIcon;
        public Sprite orderResumeFireIcon;
        public Sprite orderSingleFireIcon;
        public Sprite orderStopGuardIcon;

        // cursors
        public Texture2D deleteCursor;

        // prefabs that are not entities (projectiles; room, tile and UI helpers). Code gets an entity prefab by id: Gamesystem.GetPrefab.
        
        public GameObject baracksRoomPrefab;
        public GameObject monsterExtractorRoomPrefab;
        public GameObject resourceStorageRoomPrefab;
        public GameObject workshopRoomPrefab;
        public GameObject farmRoomPrefab;
        public GameObject warriorPortalRoomPrefab;
        public GameObject workerPortalRoomPrefab;
        public GameObject woodcuttersHutRoomPrefab;
        public GameObject minersHutRoomPrefab;

        public GameObject defaultArrow;
        public GameObject piercingArrow;
        public GameObject defaultMagicBullet;
        public GameObject defaultStoneBullet;
        public GameObject piercingStoneBullet;

        public GameObject[] bloodPrefabs;
        public GameObject roomPlaceholder;
        public GameObject roomDeletePlaceholder;
        public GameObject lineDefault;
        public GameObject trapTriggerChild;
        public GameObject trapTriggerCollider;
        public GameObject debugTextInfo;
        public GameObject markKillIndicator;
        public GameObject moveToIndicator;
        public GameObject waypointIndicator;
        public GameObject buildableTileIndicator;
        public GameObject temporaryBuildableTileIndicator;

        public GameObject projectileHitEffect;
        public GameObject hitEffect;

        [SoundGroup] public string moveToSoundEffect;
        [SoundGroup] public string genericOrderSoundEffect;
        [SoundGroup] public string uiClickSoundEffect;
        [SoundGroup] public string openTabSoundEffect;
        [SoundGroup] public string closeTabSoundEffect;
        [SoundGroup] public string deleteSoundEffect;
        [SoundGroup] public string deleteLivingSoundEffect;
        [SoundGroup] public string cannotBuildHereSoundEffect;
        [SoundGroup] public string drawRoomSoundEffect;
        [SoundGroup] public string removeRoomSoundEffect;
        [SoundGroup] public string buildSoundEffect;
        [SoundGroup] public string drawTileSoundEffect;
        [SoundGroup] public string removeTileSoundEffect;
        [SoundGroup] public string contextMenuOpenSoundEffect;
        [SoundGroup] public string buyUpgradeSoundEffect;
        [SoundGroup] public string contextMenuActionSoundEffect;
        [SoundGroup] public string categoryCollapseSoundEffect;
        [SoundGroup] public string selectBuildItemSoundEffect;
        [SoundGroup] public string onSellZombieSoundEffect;
        [SoundGroup] public string onBuyResourceSoundEffect;

        public Tile grassTile;
        public Tile defaultRoomFloorTile;
        public Tile woodenFloorTile;
        public Tile sandPathFloorTile;
        public Tile stonePathFloorTile;
        public Tile stoneBricksFloorTile;
        public Tile unwalkableTile;

        public GameObject passagePlaceholder;

        public Material selectedMaterial;
        public Material unbuildableMaterial;
        public Material hoverSelectedMaterial;
        public Material deadMaterial;
        public Material lineMaterial;
        public Material trapGreenUiMaterial;
        public Material trapBlueUiMaterial;
        public Material unbuildableMenuItemMaterial;
        public Material unbuildableMenuItemBgMaterial;
        public Material highlightedMenuItemMaterial;
        public Material highlightedMenuItemBgMaterial;
        public Material entityDrainedSoulMaterial;

        public Material actionButtonAMaterial;
        public Material actionButtonBMaterial;
        public Material actionButtonLockedMaterial;
        
        public Sprite reloadIndicatorRed;
        public Sprite reloadIndicatorYellow;
        public Sprite reloadIndicatorGreen;
        public Sprite trapIndicatorDefault;
        public Sprite trapIndicatorUpgrade1;
        public Sprite trapIndicatorUpgrade2;

        [FormerlySerializedAs("dynamicReferenceNative")]
        public SerializableDictionary<string, GameObject> dynamicReference = new SerializableDictionary<string, GameObject>();
    }
}
