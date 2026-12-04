# 入门指南

## 前置要求

- RimWorld 1.6 或 1.7
- [Harmony](https://github.com/pardeike/HarmonyRimWorld)（`brrainz.harmony`）

## 从 Steam 创意工坊安装

订阅工坊条目后，打开模组菜单启用 Map Quest Marker。Harmony 已列为前置依赖，
若已安装会自动满足。

## 手动安装

1. 下载发布压缩包或克隆本仓库。
2. 把模组文件夹放入 RimWorld 的 `Mods` 目录：
   - Steam：`<Steam>/steamapps/common/RimWorld/Mods/`
   - 文件夹内须包含 `About/`、`Languages/` 以及 `1.7/Assemblies/` 这类版本子目录
     （编译后的 DLL），由 `LoadFolders.xml` 分流。
3. 启动 RimWorld，在模组菜单启用本模组。

## 标记出现的位置

标记出现在两处，因为二者调用同一个 UI 绘制方法：

- 交易窗口，每个商人 / 己方物品行上。
- 商队 / 运输舱装载列表，每个可转移物品行上。

打开上述任一界面，查看任务书行的右侧；悬停该行可看到任务名与状态。

## 状态颜色

| 颜色 | Key | 含义 |
| --- | --- | --- |
| 绿 | `MAPQM_Status_Revealed` | 任务地点已揭示，待接取 |
| 绿 | `MAPQM_Status_Ongoing` | 任务正在进行 |
| 蓝 | `MAPQM_Status_Success` | 任务已成功完成 |
| 灰 | `MAPQM_Status_Invalid` | 失败 / 过期 / 作废 / 结果不明 |

还没揭示出任务地点的书不加标记（`MAPQM_Status_Undiscovered`，优先级 0）。
