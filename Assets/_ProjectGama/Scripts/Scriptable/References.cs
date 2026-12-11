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
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;

namespace Assets._ProjectGama.Scripts.Scriptable
{
    [CreateAssetMenu(fileName = "References Settings", menuName = "Gama/Configuration/References Settings")]
    public class References : ScriptableObject
    {
        [Required] [FoldoutGroup("Icons")] public Sprite genericIcon;

        [Required] [FoldoutGroup("Icons")] public Sprite rotateLeftIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite rotateRightIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite killIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite deleteIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite openIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite closeIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite autoOpenIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite changeTriggerIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite enableDisableIcon;

        [Required] [FoldoutGroup("Icons")] public Sprite resourceMoneyIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceWoodIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceFoodIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceDemonEssenceIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceWheatIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceCorpseIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceStoneIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceExplosiumIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceIronIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceArrowsIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceStoneBulletIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourcePiercingArrowsIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourcePiercingStoneBulletIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceShotgunAmmoIcon;

        [Required] [FoldoutGroup("Icons")] public Sprite resourceLockedIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceCheckIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceUpgrade1Icon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceUpgrade2Icon;
        [Required] [FoldoutGroup("Icons")] public Sprite resourceUpgrade3Icon;

        [Required] [FoldoutGroup("Icons")] public Sprite zombieDeadBodyIcon;

        [Required] [FoldoutGroup("Icons")] public Sprite orderAiFireIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite orderAutoFireIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite orderBurstFireIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite orderContinueWorkIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite orderStopIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite orderGuardIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite orderHoldFireIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite orderPauseWorkIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite orderResumeFireIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite orderSingleFireIcon;
        [Required] [FoldoutGroup("Icons")] public Sprite orderStopGuardIcon;

        // cursors
        [Required] [FoldoutGroup("Cursors")] public Texture2D deleteCursor;

        // prefabs
        [FoldoutGroup("Prefabs Structures")] public GameObject woodenWallPrefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject woodenBarricadeSeeThroughPrefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject thinWoodenWall;
        [FoldoutGroup("Prefabs Structures")] public GameObject woodenBarricade;
        [FoldoutGroup("Prefabs Structures")] public GameObject stoneWallPrefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject woodenDoor;
        [FoldoutGroup("Prefabs Structures")] public GameObject stoneDoor;
        [FoldoutGroup("Prefabs Structures")] public GameObject treePrefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject tree2Prefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject deadTreePrefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject fruitBushPrefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject stoneRockPrefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject explosiumRockPrefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject ironRockPrefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject lampPrefab;
        [FoldoutGroup("Prefabs Structures")] public GameObject ammoBox;
        [FoldoutGroup("Prefabs Structures")] public GameObject storageBox;
        [FoldoutGroup("Prefabs Structures")] public GameObject largeStorageBox;
        [FoldoutGroup("Prefabs Structures")] public GameObject largeWoodStorageBox;
        [FoldoutGroup("Prefabs Structures")] public GameObject largeCorpseStorageBox;
        [FoldoutGroup("Prefabs Structures")] public GameObject corpseStorageBox;
        [FoldoutGroup("Prefabs Structures")] public GameObject cctv;
        [FoldoutGroup("Prefabs Structures")] public GameObject cctvSmall;
        [FoldoutGroup("Prefabs Structures")] public GameObject workshopBench;
        [FoldoutGroup("Prefabs Structures")] public GameObject bed;
        [FoldoutGroup("Prefabs Structures")] public GameObject oven;
        [FoldoutGroup("Prefabs Structures")] public GameObject monsterExtractor;
        [FoldoutGroup("Prefabs Structures")] public GameObject warriorPortal;
        [FoldoutGroup("Prefabs Structures")] public GameObject workerPortal;
        [FoldoutGroup("Prefabs Structures")] public GameObject cropField;
        [FoldoutGroup("Prefabs Structures")] public GameObject zombieRepulsor;
        [FoldoutGroup("Prefabs Structures")] public GameObject werewolfRepulsor;
        [FoldoutGroup("Prefabs Structures")] public GameObject skeletonRepulsor;
        [FoldoutGroup("Prefabs Structures")] public GameObject woodDemonRepulsor;
        [FoldoutGroup("Prefabs Structures")] public GameObject vampireRepulsor;
        [FoldoutGroup("Prefabs Structures")] public GameObject obelisk;
        [FoldoutGroup("Prefabs Structures")] public GameObject miniObelisk;
        [FoldoutGroup("Prefabs Structures")] public GameObject zombieHouse;
        [FoldoutGroup("Prefabs Structures")] public GameObject zombieHouseStrong;
        [FoldoutGroup("Prefabs Structures")] public GameObject zombieHouseVeryStrong;
        [FoldoutGroup("Prefabs Structures")] public GameObject farm;
        [FoldoutGroup("Prefabs Structures")] public GameObject stairs;
        [FoldoutGroup("Prefabs Structures")] public GameObject woodenBunker;
        [FoldoutGroup("Prefabs Structures")] public GameObject thinStoneWall;
        [FoldoutGroup("Prefabs Structures")] public GameObject treasureChest;
        [FoldoutGroup("Prefabs Structures")] public GameObject healingWell;
        
        [FoldoutGroup("Prefabs Structures")] public GameObject centralStorage;
        [FoldoutGroup("Prefabs Structures")] public GameObject cottage;
        [FoldoutGroup("Prefabs Structures")] public GameObject forge;
        [FoldoutGroup("Prefabs Structures")] public GameObject heroPub;
        [FoldoutGroup("Prefabs Structures")] public GameObject resourceCollectorBasic;
        [FoldoutGroup("Prefabs Structures")] public GameObject resourceCollectorAdvanced;

        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject arrowTrapPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject rotatingArrowTrapPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject mudTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject bearTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject wallSpikesTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject pushTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject zombieSpawnerPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject rotateChainTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject gunTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject rotatingGunTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject shipCannonTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject rotatingStunTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject blowupManTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject decoyTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject corpsePullTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject solarBurnerTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject ballistaTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject flamethrowerTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject machinegunTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject shotgunTrap;
        
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject zombieBaitPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject werewolfBaitPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject skeletonBaitPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject vampireBaitPrefab;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject woodDemonBaitPrefab;
        
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject zombiePathBaitTileTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject zombiePathBaitTrap;
        
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject skeletonPathBaitTileTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject skeletonPathBaitTrap;
        
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject werewolfPathBaitTileTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject werewolfPathBaitTrap;
        
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject vampirePathBaitTileTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject vampirePathBaitTrap;
        
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject woodDemonPathBaitTileTrap;
        [Required] [FoldoutGroup("Prefabs Traps")] public GameObject woodDemonPathBaitTrap;

        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject soldierSpearmanPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject soldierKnightPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject soldierBlunderbussPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject soldierBowPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject soldierMagePrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject soldierMachinegunPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject workerPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject heroVanDinci;

        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieCrippledPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieCrippledFatPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieCrippledSkinnyPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieWeakPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieWeakFatPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieWeakSkinnyPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombiePrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieFatPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieSkinnyPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieEnhancedPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieCorpsePrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieEnhancedFatPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject zombieEnhancedSkinnyPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject werewolfPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject leshyPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject demonicLeshyPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject vodyanoyPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject vodyanoyMiniBossPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject armoredSkeleton;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject shootingTargetPrefab;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject skeleton;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject bloaterZombie;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject bloaterZombieEnhanced;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject bloaterZombieWeak;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject wolf;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject vampire;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject dryad;
        [Required] [FoldoutGroup("Prefabs Characters")] public GameObject lycanSpreader;

        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject woodResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject wheatResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject foodResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject demonEssenceResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject stoneResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject explosiumResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject defaultArrowResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject defaultStoneBulletResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject piercingArrowResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject piercingStoneBulletResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject corpseResource;
        [Required] [FoldoutGroup("Prefabs ResourceObjects")] public GameObject ironResource;

        [Required] [FoldoutGroup("Prefabs Rooms")] public GameObject baracksRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")] public GameObject monsterExtractorRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")] public GameObject resourceStorageRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")] public GameObject workshopRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")] public GameObject farmRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")] public GameObject warriorPortalRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")] public GameObject workerPortalRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")] public GameObject woodcuttersHutRoomPrefab;
        [Required] [FoldoutGroup("Prefabs Rooms")] public GameObject minersHutRoomPrefab;

        [Required] [FoldoutGroup("Prefabs Projectiles")] public GameObject defaultArrow;
        [Required] [FoldoutGroup("Prefabs Projectiles")] public GameObject piercingArrow;
        [Required] [FoldoutGroup("Prefabs Projectiles")] public GameObject defaultMagicBullet;
        [Required] [FoldoutGroup("Prefabs Projectiles")] public GameObject defaultStoneBullet;
        [Required] [FoldoutGroup("Prefabs Projectiles")] public GameObject piercingStoneBullet;


        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject blockedPathPrefab;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject[] bloodPrefabs;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject roomPlaceholder;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject roomDeletePlaceholder;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject lineDefault;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject trapTriggerChild;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject trapTriggerCollider;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject debugTextInfo;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject markKillIndicator;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject moveToIndicator;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject waypointIndicator;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject buildableTileIndicator;
        [Required] [FoldoutGroup("Prefabs Misc")] public GameObject temporaryBuildableTileIndicator;


        [Required] [FoldoutGroup("Prefabs Effects")] public GameObject projectileHitEffect;
        [Required] [FoldoutGroup("Prefabs Effects")] public GameObject hitEffect;

        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string moveToSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string genericOrderSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string uiClickSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string openTabSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string closeTabSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string deleteSoundEffect;
        [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string deleteLivingSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string cannotBuildHereSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string drawRoomSoundEffect;
        [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string removeRoomSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string buildSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string drawTileSoundEffect;
        [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string removeTileSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string contextMenuOpenSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string buyUpgradeSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string contextMenuActionSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string categoryCollapseSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string selectBuildItemSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string onSellZombieSoundEffect;
        [Required] [SoundGroup] [FoldoutGroup("Prefabs Sounds")] public string onBuyResourceSoundEffect;

        [Required] [FoldoutGroup("Prefabs Tiles")] public Tile grassTile;
        [Required] [FoldoutGroup("Prefabs Tiles")] public Tile defaultRoomFloorTile;
        [Required] [FoldoutGroup("Prefabs Tiles")] public Tile woodenFloorTile;
        [Required] [FoldoutGroup("Prefabs Tiles")] public Tile sandPathFloorTile;
        [Required] [FoldoutGroup("Prefabs Tiles")] public Tile stonePathFloorTile;
        [Required] [FoldoutGroup("Prefabs Tiles")] public Tile stoneBricksFloorTile;
        [Required] [FoldoutGroup("Prefabs Tiles")] public Tile unwalkableTile;

        [Required] [FoldoutGroup("Prefabs Tiles")] public GameObject passagePlaceholder;

        [Required] [FoldoutGroup("Materials")] public Material selectedMaterial;
        [Required] [FoldoutGroup("Materials")] public Material unbuildableMaterial;
        [Required] [FoldoutGroup("Materials")] public Material hoverSelectedMaterial;
        [Required] [FoldoutGroup("Materials")] public Material deadMaterial;
        [Required] [FoldoutGroup("Materials")] public Material lineMaterial;
        [Required] [FoldoutGroup("Materials")] public Material trapGreenUiMaterial;
        [Required] [FoldoutGroup("Materials")] public Material trapBlueUiMaterial;
        [Required] [FoldoutGroup("Materials")] public Material unbuildableMenuItemMaterial;
        [Required] [FoldoutGroup("Materials")] public Material unbuildableMenuItemBgMaterial;
        [Required] [FoldoutGroup("Materials")] public Material highlightedMenuItemMaterial;
        [Required] [FoldoutGroup("Materials")] public Material highlightedMenuItemBgMaterial;
        [Required] [FoldoutGroup("Materials")] public Material entityDrainedSoulMaterial;

        [Required] [FoldoutGroup("Materials")] public Material actionButtonAMaterial;
        [Required] [FoldoutGroup("Materials")] public Material actionButtonBMaterial;
        [Required] [FoldoutGroup("Materials")] public Material actionButtonLockedMaterial;
        
        [Required] [FoldoutGroup("Sprites")] public Sprite reloadIndicatorRed;
        [Required] [FoldoutGroup("Sprites")] public Sprite reloadIndicatorYellow;
        [Required] [FoldoutGroup("Sprites")] public Sprite reloadIndicatorGreen;
        [Required] [FoldoutGroup("Sprites")] public Sprite trapIndicatorDefault;
        [Required] [FoldoutGroup("Sprites")] public Sprite trapIndicatorUpgrade1;
        [Required] [FoldoutGroup("Sprites")] public Sprite trapIndicatorUpgrade2;


        [FormerlySerializedAs("dynamicReferenceNative")]
        public SerializableDictionary<string, GameObject> dynamicReference = new SerializableDictionary<string, GameObject>();
    }
}
