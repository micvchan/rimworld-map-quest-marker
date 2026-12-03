# Changelog

All notable changes to this mod. Dates are ISO. Versions follow [SemVer](https://semver.org/).

A published release page is immutable: once a version is out, its body and assets
stay as they were. A mistake found after publication is fixed here, appended to
that version's entry and marked `Archive note`. Nothing is published until the
maintainer decides a build is worth releasing.

## [0.1.0] - 2026-12-04

### Added

- Quest-status markers on Odyssey "Map" quest books in trade windows and caravan
  / transport-pod load-out lists.
- Hover tooltip listing the quest name and status; stacked copies of the same
  quest are deduplicated.
- Built-in localization: English (fallback), Simplified Chinese, Traditional
  Chinese, Japanese, Korean.
- Harmony patch against `TransferableUIUtility.DrawTransferableInfo`; no save
  structure or gameplay logic is altered.
