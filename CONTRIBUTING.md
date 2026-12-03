# Contributing

Thanks for looking. This is a small Harmony patch for RimWorld. The bar for a
PR is simple: **it fixes a real situation you actually hit.**

## Repository layout

- `Source/MapQuestMarker.cs` — the Harmony patch. One postfix on
  `TransferableUIUtility.DrawTransferableInfo`.
- `About/About.xml` — mod metadata, supported versions, Harmony dependency.
- `Languages/<Language>/Keyed/MapQuestMarker.xml` — player-facing strings,
  `MAPQM_` prefixed LangKeys.

## Strings and localization

- All player-facing text is a Keyed LangKey resolved through
  `Translator.Translate`; the C# code holds only keys, never hard-coded prose.
- Keys, status names and enum values stay English; translated prose lives in the
  `Languages/` XML files.
- When you add a status or a new string, add the key to **every** built-in
  language file and keep the key sets identical across files. The CI check
  fails if they drift apart.

## Building locally

Compiling needs the RimWorld assemblies for the target version, which are not
shipped in this repository. Maintainers build against a local RimWorld 1.6 / 1.7
install. For a documentation, translation or XML-only change, no local build is
required — the CI static check validates the XML structure and key parity.

## What is welcome

- A wrong status label, a marker that fails to appear, or a tooltip that repeats
  a book more than once.
- New translations of the `MAPQM_` strings.
- Compatibility notes for a RimWorld version this patch has not been tested on.

## What is out of scope

- Bundling RimWorld assemblies, mod DLLs, Harmony binaries or other people's code.
- Runtime network calls, memory reading, or changes to save structure / gameplay
  logic. This patch only draws a marker and a tooltip on existing UI rows.
- Features that touch novels, textbooks, blueprints or any book that does not
  grant a quest when read.

## Style

Match what is there. C# with the existing namespace and naming; keep reflection
lookups defensive (warn once instead of throwing) so an unresolved type does
not take the game down.

When you change behavior, update the README and the matching `docs/` page in both
English and `-zh`.
