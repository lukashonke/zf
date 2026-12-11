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

        // prefabs
        public GameObject woodenWallPrefab;
        public GameObject woodenBarricadeSeeThroughPrefab;
        public GameObject thinWoodenWall;
        public GameObject woodenBarricade;
        public GameObject stoneWallPrefab;
        public GameObject woodenDoor;
        public GameObject stoneDoor;
        public GameObject treePrefab;
        public GameObject tree2Prefab;
        public GameObject deadTreePrefab;
        public GameObject fruitBushPrefab;
        public GameObject stoneRockPrefab;
        public GameObject explosiumRockPrefab;
        public GameObject ironRockPrefab;
        public GameObject lampPrefab;
        public GameObject ammoBox;
        public GameObject storageBox;
        public GameObject largeStorageBox;
        public GameObject largeWoodStorageBox;
        public GameObject largeCorpseStorageBox;
        public GameObject corpseStorageBox;
        public GameObject cctv;
        public GameObject cctvSmall;
        public GameObject workshopBench;
        public GameObject bed;
        public GameObject oven;
        public GameObject monsterExtractor;
        public GameObject warriorPortal;
        public GameObject workerPortal;
        public GameObject cropField;
        public GameObject zombieRepulsor;
        public GameObject werewolfRepulsor;
        public GameObject skeletonRepulsor;
        public GameObject woodDemonRepulsor;
        public GameObject vampireRepulsor;
        public GameObject obelisk;
        public GameObject miniObelisk;
        public GameObject zombieHouse;
        public GameObject zombieHouseStrong;
        public GameObject zombieHouseVeryStrong;
        public GameObject farm;
        public GameObject stairs;
        public GameObject woodenBunker;
        public GameObject thinStoneWall;
        public GameObject treasureChest;
        public GameObject healingWell;
        
        public GameObject centralStorage;
        public GameObject cottage;
        public GameObject forge;
        public GameObject heroPub;
        public GameObject resourceCollectorBasic;
        public GameObject resourceCollectorAdvanced;

        public GameObject arrowTrapPrefab;
        public GameObject rotatingArrowTrapPrefab;
        public GameObject mudTrap;
        public GameObject bearTrap;
        public GameObject wallSpikesTrap;
        public GameObject pushTrap;
        public GameObject zombieSpawnerPrefab;
        public GameObject rotateChainTrap;
        public GameObject gunTrap;
        public GameObject rotatingGunTrap;
        public GameObject shipCannonTrap;
        public GameObject rotatingStunTrap;
        public GameObject blowupManTrap;
        public GameObject decoyTrap;
        public GameObject corpsePullTrap;
        public GameObject solarBurnerTrap;
        public GameObject ballistaTrap;
        public GameObject flamethrowerTrap;
        public GameObject machinegunTrap;
        public GameObject shotgunTrap;
        
        public GameObject zombieBaitPrefab;
        public GameObject werewolfBaitPrefab;
        public GameObject skeletonBaitPrefab;
        public GameObject vampireBaitPrefab;
        public GameObject woodDemonBaitPrefab;
        
        public GameObject zombiePathBaitTileTrap;
        public GameObject zombiePathBaitTrap;
        
        public GameObject skeletonPathBaitTileTrap;
        public GameObject skeletonPathBaitTrap;
        
        public GameObject werewolfPathBaitTileTrap;
        public GameObject werewolfPathBaitTrap;
        
        public GameObject vampirePathBaitTileTrap;
        public GameObject vampirePathBaitTrap;
        
        public GameObject woodDemonPathBaitTileTrap;
        public GameObject woodDemonPathBaitTrap;

        public GameObject soldierSpearmanPrefab;
        public GameObject soldierKnightPrefab;
        public GameObject soldierBlunderbussPrefab;
        public GameObject soldierBowPrefab;
        public GameObject soldierMagePrefab;
        public GameObject soldierMachinegunPrefab;
        public GameObject workerPrefab;
        public GameObject heroVanDinci;

        public GameObject zombieCrippledPrefab;
        public GameObject zombieCrippledFatPrefab;
        public GameObject zombieCrippledSkinnyPrefab;
        public GameObject zombieWeakPrefab;
        public GameObject zombieWeakFatPrefab;
        public GameObject zombieWeakSkinnyPrefab;
        public GameObject zombiePrefab;
        public GameObject zombieFatPrefab;
        public GameObject zombieSkinnyPrefab;
        public GameObject zombieEnhancedPrefab;
        public GameObject zombieCorpsePrefab;
        public GameObject zombieEnhancedFatPrefab;
        public GameObject zombieEnhancedSkinnyPrefab;
        public GameObject werewolfPrefab;
        public GameObject leshyPrefab;
        public GameObject demonicLeshyPrefab;
        public GameObject vodyanoyPrefab;
        public GameObject vodyanoyMiniBossPrefab;
        public GameObject armoredSkeleton;
        public GameObject shootingTargetPrefab;
        public GameObject skeleton;
        public GameObject bloaterZombie;
        public GameObject bloaterZombieEnhanced;
        public GameObject bloaterZombieWeak;
        public GameObject wolf;
        public GameObject vampire;
        public GameObject dryad;
        public GameObject lycanSpreader;

        public GameObject woodResource;
        public GameObject wheatResource;
        public GameObject foodResource;
        public GameObject demonEssenceResource;
        public GameObject stoneResource;
        public GameObject explosiumResource;
        public GameObject defaultArrowResource;
        public GameObject defaultStoneBulletResource;
        public GameObject piercingArrowResource;
        public GameObject piercingStoneBulletResource;
        public GameObject corpseResource;
        public GameObject ironResource;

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


        public GameObject blockedPathPrefab;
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
