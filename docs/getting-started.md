# Getting started

## Requirements

- RimWorld 1.6 or 1.7
- [Harmony](https://github.com/pardeike/HarmonyRimWorld) (`brrainz.harmony`)

## Install from Steam Workshop

Subscribe to the workshop item, then open the Mods menu and enable Map Quest
Marker. Harmony is listed as a dependency and is enabled automatically if you
have it.

## Install manually

1. Download the release archive or clone this repository.
2. Place the mod folder into your RimWorld `Mods` directory:
   - Steam: `<Steam>/steamapps/common/RimWorld/Mods/`
   - The folder must contain `About/`, `Languages/` and a version subfolder
     such as `1.7/Assemblies/` (compiled DLL), mapped by `LoadFolders.xml`.
3. Launch RimWorld, open the Mods menu and enable the mod.

## Where the marker appears

The marker shows up in two places, because both call the same UI draw method:

- The trade window, on each trader / colony item row.
- The caravan / transport-pod load-out list, on each transferable row.

Open one of those screens and look at the right edge of a quest book row. Hover
the row to see the quest name and status.

## Status colors

| Color | Key | Meaning |
| --- | --- | --- |
| Green | `MAPQM_Status_Revealed` | Location revealed, ready to accept |
| Green | `MAPQM_Status_Ongoing` | Quest in progress |
| Blue | `MAPQM_Status_Success` | Quest successfully finished |
| Gray | `MAPQM_Status_Invalid` | Failed / expired / invalidated / outcome unknown |

A book whose quest location has not been revealed yet is left unmarked
(`MAPQM_Status_Undiscovered`, priority 0).
