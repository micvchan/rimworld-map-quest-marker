# Map Quest Marker

**English** | [中文说明](README.zh-CN.md)

[![build](https://github.com/micvchan/rimworld-map-quest-marker/actions/workflows/build.yml/badge.svg)](https://github.com/micvchan/rimworld-map-quest-marker/actions/workflows/build.yml)
[![license](https://img.shields.io/github/license/micvchan/rimworld-map-quest-marker)](LICENSE)
[![RimWorld](https://img.shields.io/badge/RimWorld-1.6%20%7C%201.7-informational)](https://rimworldgame.com)
[![version](https://img.shields.io/badge/mod%20version-0.1.0-blue)](About/About.xml)

Tags each Odyssey "Map" quest book in trade windows and caravan / transport-pod
load-out lists by quest status, so you do not have to open every book to check
its state. Hover the marker to see the quest name and status.

> Unofficial project, not affiliated with Ludeon Studios. You need your own
> legitimate copy of RimWorld.

## What it marks

| Color | Status | Meaning |
| --- | --- | --- |
| Green | Revealed | Location revealed, ready to accept |
| Green | Ongoing | Quest in progress |
| Blue | Completed | Quest successfully finished |
| Gray | Invalid | Failed / expired / invalidated / outcome unknown |

Books whose quest location has not been revealed yet are left unmarked.

Only books that grant a quest when read are affected. Novels, textbooks,
blueprints and other books are untouched. The mod does not alter save structure
or gameplay logic; disabling it restores the vanilla display.

## Requirements

- RimWorld 1.6 or 1.7
- [Harmony](https://github.com/pardeike/HarmonyRimWorld) (`brrainz.harmony`)

## Installation

**Steam Workshop (recommended):** subscribe to the workshop item and enable it
in the Mods menu.

**Manual:** download the source / release archive, place the mod folder into
your RimWorld `Mods` directory, then enable it in the Mods menu.

## Localization

Built-in languages: English (fallback), Simplified Chinese, Traditional Chinese,
Japanese, Korean. Every player-facing string is a Keyed LangKey with the
`MAPQM_` prefix; see `Languages/<Language>/Keyed/MapQuestMarker.xml`. Other
languages can be added by copying that skeleton and translating the entries.

## Repository layout

```
About/           Mod metadata (About.xml)
LoadFolders.xml  Maps 1.6 / 1.7 builds to their version subfolders
Languages/       Keyed translations, one folder per built-in language
Source/          Harmony patch source (MapQuestMarker.cs)
docs/            Bilateral documentation (English + -zh)
```

Compiled DLLs are produced locally or by a release and are not committed to
this repository.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Bug reports and feature requests use the
templates under `.github/ISSUE_TEMPLATE/`.

## License

[MIT](LICENSE) © 2026 micvchan
