# Troubleshooting

## The marker does not appear at all

1. Confirm the mod is enabled in the Mods menu and its version matches your game
   (1.6 / 1.7).
2. Confirm Harmony (`brrainz.harmony`) is installed and enabled.
3. Open a trade window or a caravan / transport-pod load-out list — the marker
   only draws there, not on the map or in the inventory.
4. Check the game log for a `[Map Quest Marker]` warning. A warning about being
   unable to resolve `BookOutcomeDoer_GiveQuest.quest` means the internal type or
   field changed in your game version; note the RimWorld version in an issue.

## The tooltip does not show when I hover

The hit area is the whole item row, not just the short status label. Hover the
row itself. If the tooltip still does not appear, confirm no other mod overrides
the same row's tooltip handler.

## A status looks wrong

Open an issue with the RimWorld version, the quest state in the quest window, and
what label / color the row shows. The status mapping lives in
`Source/MapQuestMarker.cs` (`Describe`).

## Reporting an issue

Please include: RimWorld version, whether Harmony is enabled, the other mods in
your active list (or a trimmed list), and the relevant log lines. Redact save
names and personal paths before posting.
