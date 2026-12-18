# Vanilla barcodes

Constants from `BoneLib.CommonBarcodes` (BoneLib 3.2.2). Use the constant in code, e.g. `CommonBarcodes.Guns.M1911`; the raw string is here for configs and other tools. Each class also has an `All` list (`CommonBarcodes.Guns.All.GetRandom()`).

Sections: Avatars, Maps, NPCs, Guns, Melee, Misc. Search this file for the item name.

## How to use a barcode

| Kind | Call |
|---|---|
| Guns, Melee, Misc, NPCs | `HelperMethods.SpawnCrate(barcode, position, Quaternion.identity, Vector3.one)` |
| Maps | `SceneStreamer.Load(new Barcode(barcode), new Barcode(CommonBarcodes.Maps.LoadDefault))` |
| Avatars | `Player.RigManager.SwapAvatarCrate(new Barcode(barcode), true, (Il2CppSystem.Action<bool>)null)` |

- `Maps.LoadDefault` and `Maps.LoadMod` are loading-screen levels, meant as the second argument.
- `NPCs` and `Avatars` share names (`Ford`, `PeasantFemaleA`, `Skeleton`); the barcodes differ, so take the constant from the right class.
- A wrong or uninstalled barcode spawns nothing.

```csharp
// every gun in one menu page
Page guns = Page.Root.CreatePage("All guns", Color.white, 8);
for (int i = 0; i < CommonBarcodes.Guns.All.Count; i++)
{
    string barcode = CommonBarcodes.Guns.All[i];
    guns.CreateFunction($"Gun {i + 1}", Color.white, () =>
    {
        Transform head = Player.Head;
        if (head != null)
            HelperMethods.SpawnCrate(barcode, head.position + head.forward, Quaternion.identity, Vector3.one);
    });
}
```

## Modded and other content

This list is only what BoneLib names. For anything else:

- A modded crate's barcode is usually `Author.PalletName.Spawnable.ItemName` (or `.Avatar.`, `.Level.`). Read it from the crate in the Asset Warehouse, or from the packed pallet's JSON.
- To learn the barcode of the level you are in, log `info.barcode` from `Hooking.OnLevelLoaded`.

**Using your own pallet from a code mod.** A pallet can't run C#, but your mod can spawn its items by barcode, react to its levels, and cope when it isn't installed. Name the pallet as a dependency in your README. Making the pallet is the `bonelab-marrow-sdk` skill's job.

```csharp
Hooking.OnLevelLoaded += info =>
{
    if (info.barcode != "Author.PalletName.Level.MyArena") return;
    LoggerInstance.Msg("My arena loaded");
};
```

Read the real barcode from the crate's inspector in Unity, and don't assume a barcode resolves: it works only if that pallet is installed, and only after the Asset Warehouse is ready.

## Avatars

| Constant | Barcode |
|---|---|
| `Heavy` | `fa534c5a83ee4ec6bd641fec424c4142.Avatar.Heavy` |
| `Fast` | `fa534c5a83ee4ec6bd641fec424c4142.Avatar.Fast` |
| `Short` | `fa534c5a83ee4ec6bd641fec424c4142.Avatar.CharFurv4GB` |
| `Tall` | `fa534c5a83ee4ec6bd641fec424c4142.Avatar.CharTallv4` |
| `Strong` | `fa534c5a83ee4ec6bd641fec424c4142.Avatar.Strong` |
| `Light` | `SLZ.BONELAB.Content.Avatar.Anime` |
| `Jimmy` | `SLZ.BONELAB.Content.Avatar.CharJimmy` |
| `FordBW` | `SLZ.BONELAB.Content.Avatar.FordBW` |
| `FordBL` | `SLZ.BONELAB.Content.Avatar.CharFord` |
| `PeasantFemaleA` | `SLZ.BONELAB.Core.Avatar.PeasantFemaleA` |
| `PeasantFemaleB` | `c3534c5a-10bf-48e9-beca-4ca850656173` |
| `PeasantFemaleC` | `c3534c5a-2236-4ce5-9385-34a850656173` |
| `PeasantMaleA` | `c3534c5a-87a3-48b2-87cd-f0a850656173` |
| `PeasantMaleB` | `c3534c5a-f12c-44ef-b953-b8a850656173` |
| `PeasantMaleC` | `c3534c5a-3763-4ddf-bd86-6ca850656173` |
| `Nullbody` | `SLZ.BONELAB.Content.Avatar.Nullbody` |
| `Skeleton` | `fa534c5a83ee4ec6bd641fec424c4142.Avatar.Charskeleton` |
| `SecurityGuard` | `c3534c5a-d388-4945-b4ff-9c7a53656375` |
| `DuckSeasonDog` | `SLZ.BONELAB.Content.Avatar.DogDuckSeason` |
| `PolyBlank` | `c3534c5a-94b2-40a4-912a-24a8506f6c79` |
| `PolyDebugger` | `SLZ.BONELAB.NoBuild.Avatar.PolyDebugger` |

## Maps

| Constant | Barcode |
|---|---|
| `MainMenu` | `c2534c5a-80e1-4a29-93ca-f3254d656e75` |
| `Descent` | `c2534c5a-4197-4879-8cd3-4a695363656e` |
| `BLHub` | `c2534c5a-6b79-40ec-8e98-e58c5363656e` |
| `LongRun` | `c2534c5a-56a6-40ab-a8ce-23074c657665` |
| `MineDive` | `c2534c5a-54df-470b-baaf-741f4c657665` |
| `BigAnomaly` | `c2534c5a-7601-4443-bdfe-7f235363656e` |
| `StreetPuncher` | `SLZ.BONELAB.Content.Level.LevelStreetPunch` |
| `SprintBridge` | `SLZ.BONELAB.Content.Level.SprintBridge04` |
| `MagmaGate` | `SLZ.BONELAB.Content.Level.SceneMagmaGate` |
| `Moonbase` | `SLZ.BONELAB.Content.Level.MoonBase` |
| `MonogonMotorway` | `SLZ.BONELAB.Content.Level.LevelKartRace` |
| `PillarClimb` | `c2534c5a-c056-4883-ac79-e051426f6964` |
| `BigAnomaly2` | `SLZ.BONELAB.Content.Level.LevelBigAnomalyB` |
| `Ascent` | `c2534c5a-db71-49cf-b694-24584c657665` |
| `Home` | `SLZ.BONELAB.Content.Level.LevelOutro` |
| `VoidG114` | `fa534c5a868247138f50c62e424c4144.Level.VoidG114` |
| `Baseline` | `c2534c5a-61b3-4f97-9059-79155363656e` |
| `Tuscany` | `c2534c5a-2c4c-4b44-b076-203b5363656e` |
| `MuseumBasement` | `fa534c5a83ee4ec6bd641fec424c4142.Level.LevelMuseumBasement` |
| `HalfwayPark` | `fa534c5a83ee4ec6bd641fec424c4142.Level.LevelHalfwayPark` |
| `GunRange` | `fa534c5a83ee4ec6bd641fec424c4142.Level.LevelGunRange` |
| `Holochamber` | `fa534c5a83ee4ec6bd641fec424c4142.Level.LevelHoloChamber` |
| `BigBoneBowling` | `fa534c5a83ee4ec6bd641fec424c4142.Level.LevelKartBowling` |
| `Mirror` | `SLZ.BONELAB.Content.Level.LevelMirror` |
| `NeonTrial` | `c2534c5a-4f3b-480e-ad2f-69175363656e` |
| `DropPit` | `c2534c5a-de61-4df9-8f6c-416954726547` |
| `TunnelTipper` | `c2534c5a-c180-40e0-b2b7-325c5363656e` |
| `FantasyArena` | `fa534c5a868247138f50c62e424c4144.Level.LevelArenaMin` |
| `ContainerYard` | `c2534c5a-162f-4661-a04d-975d5363656e` |
| `DungeonWarrior` | `c2534c5a-5c2f-4eef-a851-66214c657665` |
| `Rooftops` | `c2534c5a-c6ac-48b4-9c5f-b5cd5363656e` |
| `NeonParkour` | `fa534c5a83ee4ec6bd641fec424c4142.Level.SceneparkourDistrictLogic` |
| `LoadDefault` | `fa534c5a83ee4ec6bd641fec424c4142.Level.DefaultLoad` |
| `LoadMod` | `SLZ.BONELAB.CORE.Level.LevelModLevelLoad` |

## NPCs

| Constant | Barcode |
|---|---|
| `Crablet` | `c1534c5a-4583-48b5-ac3f-eb9543726162` |
| `CrabletPlus` | `c1534c5a-af28-46cb-84c1-012343726162` |
| `Cultist` | `SLZ.BONELAB.Content.Spawnable.NPCCultist` |
| `EarlyExitZombie` | `c1534c5a-2ab7-46fe-b0d6-7495466f7264` |
| `Ford` | `c1534c5a-3fd8-4d50-9eaf-0695466f7264` |
| `Nullbody` | `c1534c5a-d82d-4f65-89fd-a4954e756c6c` |
| `NullbodyAgent` | `c1534c5a-0e54-4d5b-bdb8-31754e756c6c` |
| `NullbodyCorrupted` | `c1534c5a-2775-4009-9447-22d94e756c6c` |
| `Nullrat` | `c1534c5a-ef15-44c0-88ae-aebc4e756c6c` |
| `OmniProjectorHazmat` | `c1534c5a-7c6d-4f53-b61c-e4024f6d6e69` |
| `OmniProjectorNonHazmat` | `c1534c5a-9c8a-47b8-8ceb-70b3456e656d` |
| `OmniTurret` | `c1534c5a-0df5-495d-8421-75834f6d6e69` |
| `PeasantFemaleA` | `SLZ.BONELAB.Content.Spawnable.NPCPeasantFemL` |
| `PeasantFemaleB` | `SLZ.BONELAB.Content.Spawnable.NPCPeasantFemM` |
| `PeasantFemaleC` | `SLZ.BONELAB.Content.Spawnable.NPCPeasantFemS` |
| `PeasantMaleA` | `SLZ.BONELAB.Content.Spawnable.NPCPeasantMaleL` |
| `PeasantMaleB` | `SLZ.BONELAB.Content.Spawnable.NPCPeasantMaleM` |
| `PeasantMaleC` | `SLZ.BONELAB.Content.Spawnable.NPCPeasantMaleS` |
| `PeasantNull` | `SLZ.BONELAB.Content.Spawnable.NPCPeasantNull` |
| `SecurityGuard` | `SLZ.BONELAB.Content.Spawnable.NPCSecurityGuard` |
| `Skeleton` | `c1534c5a-de57-4aa0-9021-5832536b656c` |
| `SkeletonFireMage` | `c1534c5a-bd53-469d-97f1-165e4e504353` |
| `SkeletonSteel` | `c1534c5a-a750-44ca-9730-b487536b656c` |
| `VoidTurret` | `c1534c5a-290e-4d56-9b8e-ad95566f6964` |

## Guns

| Constant | Barcode |
|---|---|
| `M1911` | `c1534c5a-fcfc-4f43-8fb0-d29531393131` |
| `Eder22` | `c1534c5a-2a4f-481f-8542-cc9545646572` |
| `RedEder22` | `SLZ.BONELAB.Content.Spawnable.HandgunEder22training` |
| `eHGBlaster` | `SLZ.BONELAB.CORE.Spawnable.GunEHG` |
| `Gruber` | `c1534c5a-9f55-4c56-ae23-d33b47727562` |
| `M9` | `c1534c5a-aade-4fa1-8f4b-d4c547756e4d` |
| `P350` | `c1534c5a-bcb7-4f02-a4f5-da9550333530` |
| `PT8Alaris` | `c1534c5a-50cf-4500-83d5-c0b447756e50` |
| `Stapler` | `fa534c5a868247138f50c62e424c4144.Spawnable.Stapler` |
| `AKM` | `c1534c5a-a6b5-4177-beb8-04d947756e41` |
| `Garand` | `SLZ.BONELAB.Content.Spawnable.RifleM1Garand` |
| `M16ACOG` | `c1534c5a-ea97-495d-b0bf-ac955269666c` |
| `M16Holosight` | `c1534c5a-cc53-4aac-b842-46955269666c` |
| `M16IronSights` | `c1534c5a-9112-49e5-b022-9c955269666c` |
| `M16LaserForegrip` | `c1534c5a-4e5b-4fb7-be33-08955269666c` |
| `MK18HoloForegrip` | `SLZ.BONELAB.Content.Spawnable.RifleMK18HoloForegrip` |
| `MK18Holosight` | `c1534c5a-c061-4c5c-a5e2-3d955269666c` |
| `MK18IronSights` | `c1534c5a-f3b6-4161-a525-a8955269666c` |
| `MK18LaserForegrip` | `c1534c5a-ec8e-418a-a545-cf955269666c` |
| `MK18Naked` | `c1534c5a-5c2b-4cb4-ae31-e7955269666c` |
| `MK18Sabrelake` | `c1534c5a-4b3e-4288-849c-ce955269666c` |
| `FAB` | `c1534c5a-2774-48db-84fd-778447756e46` |
| `M590A1` | `c1534c5a-7f05-402f-9320-609647756e35` |
| `M4` | `c1534c5a-e0b5-4d4b-9df3-567147756e4d` |
| `DuckSeasonShotgun` | `c1534c5a-571f-43dc-8bc6-8e9553686f74` |
| `MP5` | `c1534c5a-d00c-4aa8-adfd-3495534d474d` |
| `MP5KFlashlight` | `c1534c5a-3e35-4aeb-b1ec-4a95534d474d` |
| `MP5KHolosight` | `fa534c5a83ee4ec6bd641fec424c4142.Spawnable.MP5KRedDotSight` |
| `MP5KIronsights` | `c1534c5a-9f54-4f32-b8b9-f295534d474d` |
| `MP5KLaser` | `c1534c5a-ccfa-4d99-af97-5e95534d474d` |
| `MP5KSabrelake` | `c1534c5a-6670-4ac2-a82a-a595534d474d` |
| `PDRC` | `c1534c5a-04d7-41a0-b7b8-5a95534d4750` |
| `UMP` | `c1534c5a-40e5-40e0-8139-194347756e55` |
| `UZI` | `c1534c5a-8d03-42de-93c7-f595534d4755` |
| `Vector` | `c1534c5a-4c47-428d-b5a5-b05747756e56` |

## Melee

| Constant | Barcode |
|---|---|
| `BarbedBat` | `c1534c5a-e962-46dd-b1ef-f39542617262` |
| `BaseballBat` | `c1534c5a-6441-40aa-a070-909542617365` |
| `Baseball` | `c1534c5a-837c-43ca-b4b5-33d842617365` |
| `Baton` | `fa534c5a868247138f50c62e424c4144.Spawnable.Baton` |
| `Crowbar` | `c1534c5a-0c8a-4b82-9f8b-7a9543726f77` |
| `ElectricGuitar` | `SLZ.BONELAB.Content.Spawnable.ElectricGuitar` |
| `FryingPan` | `c1534c5a-d0e9-4d53-9218-e76446727969` |
| `GolfClub` | `c1534c5a-8597-4ffe-892e-b995476f6c66` |
| `Hammer` | `c1534c5a-11d0-4632-b36e-fa9548616d6d` |
| `HandHammer` | `c1534c5a-dfa6-466d-9ab7-bf9548616e64` |
| `LeadPipe` | `c1534c5a-f6f9-4c96-b88e-91d74c656164` |
| `MorningStar` | `c1534c5a-3d5c-4f9f-92fa-c24c4d656c65` |
| `Shovel` | `c1534c5a-5d31-488d-b5b3-aa1c53686f76` |
| `Sledgehammer` | `c1534c5a-1f5a-4993-bbc1-03be4d656c65` |
| `SpikedClub` | `c1534c5a-f5a3-4204-a199-a1e14d656c65` |
| `TrashcanLid` | `c1534c5a-d30c-4c18-9f5f-7cfe54726173` |
| `VikingShield` | `c1534c5a-6d15-47c7-9ad4-b04156696b69` |
| `Warhammer` | `c1534c5a-f6f3-46e2-aa51-67214d656c65` |
| `Wrench` | `c1534c5a-02e7-43cf-bc8d-26955772656e` |
| `AxeDouble` | `c1534c5a-6d6b-4414-a9f2-af034d656c65` |
| `AxeFirefighter` | `c1534c5a-4774-460f-a814-149541786546` |
| `AxeHorror` | `c1534c5a-0ba6-4876-be9c-216741786548` |
| `BastardSword` | `c1534c5a-d086-4e27-918d-ee9542617374` |
| `ChefKnife` | `c1534c5a-8036-440a-8830-b99543686566` |
| `Cleaver` | `c1534c5a-3481-4025-9d28-2e95436c6561` |
| `CombatKnife` | `c1534c5a-1fb8-477c-afbe-2a95436f6d62` |
| `Dagger` | `c1534c5a-d3fc-4987-a93d-d79544616767` |
| `HalfSword` | `c1534c5a-53ae-487e-956f-707148616c66` |
| `Hatchet` | `c1534c5a-d605-4f85-870d-f68848617463` |
| `IceAxe` | `SLZ.BONELAB.Content.Spawnable.MeleeIceAxe` |
| `Katana` | `c1534c5a-282b-4430-b009-58954b617461` |
| `Katar` | `c1534c5a-e606-4a82-878c-652f4b617461` |
| `Kunai` | `c1534c5a-f0d1-40b6-9f9b-c19544616767` |
| `Machete` | `c1534c5a-a767-4a58-b3ef-26064d616368` |
| `NorseAxe` | `c1534c5a-e75f-4ded-aa5a-a27b4178655f` |
| `Pickaxe` | `c1534c5a-f943-42a8-a994-6e955069636b` |
| `Spear` | `c1534c5a-a97f-4bff-b512-e44d53706561` |
| `SwordClaymore` | `c1534c5a-b59c-4790-9b09-499553776f72` |

## Misc

| Constant | Barcode |
|---|---|
| `GoKart` | `fa534c5a83ee4ec6bd641fec424c4142.Spawnable.VehicleGokart` |
| `OmniWay` | `fa534c5a868247138f50c62e424c4144.Spawnable.OmniWay` |
| `SpawnGun` | `c1534c5a-5747-42a2-bd08-ab3b47616467` |
| `NimbusGun` | `c1534c5a-6b38-438a-a324-d7e147616467` |
| `BoardGun` | `c1534c5a-e777-4d15-b0c1-3195426f6172` |
| `BalloonGun` | `c1534c5a-e963-4a7c-8c7e-1195546f7942` |
| `Constrainer` | `c1534c5a-3813-49d6-a98c-f595436f6e73` |
| `DevManipulator` | `c1534c5a-c6a8-45d0-aaa2-2c954465764d` |
| `GravityCup` | `c1534c5a-87ce-436d-b00c-ef9547726176` |
| `GravityPlate` | `c1534c5a-a1c3-437b-85ac-e09547726176` |
| `PowerPuncher` | `c1534c5a-cebf-42cc-be3a-4595506f7765` |
| `BoxTurret` | `SLZ.BONELAB.Content.Spawnable.BoxTurret` |
