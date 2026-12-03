# Localization

## Built-in languages

| Folder | Language |
| --- | --- |
| `English` | English (fallback when another language has no entry) |
| `SimplifiedChinese` | 简体中文 |
| `TraditionalChinese` | 繁體中文 |
| `Japanese` | 日本語 |
| `Korean` | 한국어 |

All strings live in `Languages/<Language>/Keyed/MapQuestMarker.xml`, rooted at
`<LanguageData>`. Keys carry the `MAPQM_` prefix so they do not collide with
other mods.

## Keys

### Status labels (short text on the row)

| Key | English |
| --- | --- |
| `MAPQM_Status_Undiscovered` | Undiscovered |
| `MAPQM_Status_Revealed` | Revealed |
| `MAPQM_Status_Ongoing` | Ongoing |
| `MAPQM_Status_Success` | Completed |
| `MAPQM_Status_Invalid` | Invalid |

### Tooltip descriptions

| Key | English |
| --- | --- |
| `MAPQM_Tip_Undiscovered` | Quest location not revealed yet |
| `MAPQM_Tip_Revealed` | Quest revealed, ready to accept |
| `MAPQM_Tip_Ongoing` | Quest in progress |
| `MAPQM_Tip_Success` | Quest completed |
| `MAPQM_Tip_Failed` | Quest failed |
| `MAPQM_Tip_Expired` | Offer expired |
| `MAPQM_Tip_Invalid` | Quest invalidated |
| `MAPQM_Tip_Unknown` | Outcome unknown |

## Add a translation

1. Copy an existing language folder, e.g. `Languages/English/`, to the target
   RimWorld language folder name (see the game's own language folder names).
2. Translate every value; keep the keys exactly as they are.
3. Keep the 13 keys identical across every language file. The CI check fails if
   a key is missing or duplicated in one file.

If a key is absent in the active language, RimWorld falls back to the English
entry.
