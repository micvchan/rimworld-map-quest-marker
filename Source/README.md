# Source code — Map Quest Marker

**English** | [中文](#中文)

This folder holds the C# source for the Map Quest Marker Harmony patch. The
shipped mod folder already contains the compiled DLLs under
`1.6/Assemblies/` and `1.7/Assemblies/` (mapped by `LoadFolders.xml`);
these sources are included for review and for anyone who wants to rebuild the DLL
locally. The authoritative repository (commit history, issues, CI) lives at:

https://github.com/micvchan/rimworld-map-quest-marker

## Files

- `MapQuestMarker.cs` — one Harmony postfix on
  `TransferableUIUtility.DrawTransferableInfo`; namespace `MapQuestMarker`.

## Dependencies to build

- A legitimate RimWorld 1.6 or 1.7 install (its managed assemblies are **not**
  bundled here).
- [Harmony](https://github.com/pardeike/HarmonyRimWorld)
  (`brrainz.harmony`); reference its `0Harmony.dll`.

Reference the game's `Assembly-CSharp.dll` / `RimWorld.dll` (RimWorld and Verse
namespaces) and the UnityEngine assemblies shipped with the game. Build the
single source file against the target game version, then place the resulting
binary at `<version>/Assemblies/MapQuestMarker.dll` (e.g. `1.7/Assemblies/`).
The same source compiles for both 1.6 and 1.7; rebuild separately for each target.

## PackageId / Harmony Id

`micvchan.mapquestmarker` (the same string is used for the packageId and the
Harmony instance Id).

## License

Released under the MIT license. The full license text lives in the repository.

---

# 中文

本目录是 Map Quest Marker 这个 Harmony 补丁的 C# 源码。模组包里已附带编译好的
DLL，位于 `1.6/Assemblies/` 与 `1.7/Assemblies/`（由 `LoadFolders.xml` 分流）；
这里的源码供审核，也方便需要的人在本地重新编译 DLL。权威仓库（提交历史、Issue、CI）见：

https://github.com/micvchan/rimworld-map-quest-marker

## 文件

- `MapQuestMarker.cs` —— 在 `TransferableUIUtility.DrawTransferableInfo` 上打
  一个 Harmony postfix；命名空间 `MapQuestMarker`。

## 编译所需依赖

- 自备正版 RimWorld 1.6 或 1.7 安装（游戏程序集**不**随本包提供）。
- [Harmony](https://github.com/pardeike/HarmonyRimWorld)
  （`brrainz.harmony`）；引用其 `0Harmony.dll`。

引用游戏的 `Assembly-CSharp.dll` / `RimWorld.dll`（RimWorld、Verse 命名空间）
以及游戏自带的 UnityEngine 程序集。针对目标游戏版本编译这一个源文件，再把产出
的二进制放到 `<版本>/Assemblies/MapQuestMarker.dll`（如 `1.7/Assemblies/`）。同一份
源码分别编译 1.6 与 1.7 两个版本。

## PackageId / Harmony Id

`micvchan.mapquestmarker`（packageId 与 Harmony 实例 Id 同名）。

## 许可

以 MIT 许可发布，完整许可文本见仓库。
