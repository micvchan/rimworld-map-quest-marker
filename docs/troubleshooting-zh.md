# 排查指南

## 标记完全不出现

1. 在模组菜单确认本模组已启用，且版本与游戏匹配（1.6 / 1.7）。
2. 确认 Harmony（`brrainz.harmony`）已安装并启用。
3. 打开交易窗口或商队 / 运输舱装载列表——标记只在这两处绘制，地图界面与
   物品栏里不会出现。
4. 在游戏日志里查找 `[Map Quest Marker]` 警告。若提示无法解析
   `BookOutcomeDoer_GiveQuest.quest`，说明当前游戏版本改了内部类型或字段，
   请在 issue 中注明 RimWorld 版本。

## 悬停不显示 tooltip

命中区是整行物品，不只是右侧的短状态文字，请悬停整行。若仍不出现，确认
没有其他模组覆盖同一行的 tooltip 处理。

## 状态显示不对

提 issue 时请附上：RimWorld 版本、任务窗口里的任务状态、行上显示的标签与
颜色。状态映射见 `Source/MapQuestMarker.cs`（`Describe`）。

## 提 issue 前

请附上：RimWorld 版本、Harmony 是否启用、当前启用的其他模组清单（可精简）、
相关日志行。公开发帖前隐去存档名与个人路径。
