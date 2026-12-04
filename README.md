# HEMA VR (Blade & Sorcery mod)

A mod for Blade & Sorcery: Nomad on the Quest 3 that tries to make the enemies fight more like real HEMA (historical European martial arts) fencers, so sparring in VR is closer to sparring at the club.

It is a personal project and still being tested on the headset.

## What it does

- **HEMA rating slider:** sets enemy skill from 0 (beginner) to 2200 (world class). The rating changes how fast they attack, how quickly they react to parry, how often they riposte and how often they feint.
- **Enemy behaviour:**
  - waiting while you are mid-swing instead of walking into your cut
  - punishing a missed attack in your recovery
  - learning which target you attack most and defending it more
  - feints and counter-attacks after being hit at higher ratings
  - stepping back from a fast incoming strike
- **Historical loadouts:** enemy waves with weapon styles such as longsword, sabre, rapier and dagger, smallsword, arming sword and buckler, messer and poleaxe.
- **Training HUD:** a panel fixed to your body (look up and to the left) showing drills for the weapon in your hand, for example Vom Tag, Zornhau and Unterhau for longsword. Harder drills unlock as the rating goes up.
- **Options:**
  - turn off enemy spells and rock throwing
  - lock out your own spells and telekinesis
  - stop slow motion so the timing stays real

## Files

- `Scripts/`: the C# mod code (a ThunderScript), built as its own assembly with `HemaAI.asmdef`.
  - `HemaAIMod.cs`: main entry point, mod options and enemy tracking.
  - `HemaRatingMapper.cs`, `HemaRatingProfile.cs`: turn the rating into AI settings.
  - `HemaEnemyModifier.cs`: applies those settings to each enemy as it spawns.
  - `PlayerStateTracker.cs`: watches your hand speed and attack habits.
  - `HemaWeaponTracker.cs`, `HemaWeaponClassifier.cs`: work out what weapon you are holding.
  - `HemaMoveCurriculum.cs`, `HemaMoveData.cs`, `HemaTrainingHud.cs`: the drills and the training panel.
- `generate_hema_full.py`: makes the brain, loot table, container and wave JSON files for each rating tier and weapon style.
- `generate_hema_variants.py`: makes extra loot tables, containers and waves for the weapon loadouts.

## Building it

You need the Blade & Sorcery SDK (BasSDK) from Warpfrog, Unity and a Quest 3 in developer mode.

1. Copy `Scripts/` into `Assets/Mods/HemaAI/` in the SDK project.
2. Run the two generator scripts from the BasSDK folder (or set `BAS_SDK` to its path). They read the game's default brains in `BuildStaging/Catalogs/Default` and write the mod's JSON to `BuildStaging/Catalogs/Mods/HemaAI`.
3. Build the mod with the SDK's Asset Bundle Builder, then copy the HemaAI folder to the Mods folder on the headset.

The generated JSON is not included because it is built from the game's own data files. The SDK and the game are not included either.

## Things I learned

- Quest mods run through IL2CPP and HybridCLR, so some normal C# tricks do not work on the headset. Mod methods have to be `override`, not `new`, or the game never calls them.
- Some mod option slider setups load fine on PC but crash on the Quest. `ModOptionFloatValues(min, max, step)` was the one that worked.
- There is no event for an item being spawned, so the weapon tracker polls the active items instead.

## Credits

Blade & Sorcery and the ThunderRoad SDK are made by Warpfrog. This is a fan mod and is not connected to or supported by Warpfrog.
