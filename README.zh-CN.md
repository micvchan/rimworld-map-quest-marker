# 地图任务标记（Map Quest Marker）

[English](README.md) | **中文**

[![build](https://github.com/micvchan/rimworld-map-quest-marker/actions/workflows/build.yml/badge.svg)](https://github.com/micvchan/rimworld-map-quest-marker/actions/workflows/build.yml)
[![license](https://img.shields.io/github/license/micvchan/rimworld-map-quest-marker)](LICENSE)
[![RimWorld](https://img.shields.io/badge/RimWorld-1.6%20%7C%201.7-informational)](https://rimworldgame.com)
[![version](https://img.shields.io/badge/mod%20version-0.1.0-blue)](About/About.xml)

在交易窗口与商队 / 运输舱装载列表里，把读完会揭示任务地点的奥德赛地图任务书
按任务状态打上标记，免去逐张点开核对；鼠标悬停标记可看到对应任务名与状态。

> 非官方项目，与 Ludeon Studios 无关。需要自备正版 RimWorld。

## 标记状态

| 颜色 | 状态 | 含义 |
| --- | --- | --- |
| 绿 | 已揭示 | 任务地点已揭示，待接取 |
| 绿 | 进行中 | 任务正在进行 |
| 蓝 | 已完成 | 任务已成功完成 |
| 灰 | 已失效 | 失败 / 过期 / 作废 / 结果不明 |

还没揭示出任务地点的新书不加标记。

只对读完会给出任务的地图书生效，普通小说、教材、蓝图等书籍不受影响；
不改动存档结构与玩法逻辑，停用本模组即恢复原版显示。

## 前置要求

- RimWorld 1.6 或 1.7
- [Harmony](https://github.com/pardeike/HarmonyRimWorld)（`brrainz.harmony`）

## 安装

**Steam 创意工坊（推荐）**：订阅工坊条目后，在模组菜单启用。

**手动**：下载源码 / 发布压缩包，把模组文件夹放入 RimWorld 的 `Mods` 目录，
再在模组菜单启用。

## 本地化

内置语言：English（兜底）、简体中文、繁体中文、日语、韩语。所有面向玩家的文字
都是带 `MAPQM_` 前缀的 Keyed LangKey，见
`Languages/<语言>/Keyed/MapQuestMarker.xml`；可照该骨架复制后补译其他语言。

## 仓库结构

```
About/           模组元数据（About.xml）
LoadFolders.xml  将 1.6 / 1.7 版本映射到各自版本子目录
Languages/       Keyed 翻译，每种内置语言一个目录
Source/          Harmony 补丁源码（MapQuestMarker.cs）
docs/            双语文档（英文 + -zh）
```

编译后的 DLL 在本地或发布流程中生成，不入库本仓库。

## 贡献

见 [CONTRIBUTING.md](CONTRIBUTING.md)。报错与功能建议使用
`.github/ISSUE_TEMPLATE/` 下的模板提交。

## 许可

[MIT](LICENSE) © 2026 micvchan
