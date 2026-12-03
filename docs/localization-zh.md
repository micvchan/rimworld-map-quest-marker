# 本地化

## 内置语言

| 目录 | 语言 |
| --- | --- |
| `English` | English（其他语言缺条目时的兜底） |
| `SimplifiedChinese` | 简体中文 |
| `TraditionalChinese` | 繁體中文 |
| `Japanese` | 日本語 |
| `Korean` | 한국어 |

所有文字位于 `Languages/<语言>/Keyed/MapQuestMarker.xml`，根节点为
`<LanguageData>`。Key 统一带 `MAPQM_` 前缀，避免与其他模组冲突。

## Key 清单

### 状态短词（行内文字）

| Key | 英文 |
| --- | --- |
| `MAPQM_Status_Undiscovered` | Undiscovered |
| `MAPQM_Status_Revealed` | Revealed |
| `MAPQM_Status_Ongoing` | Ongoing |
| `MAPQM_Status_Success` | Completed |
| `MAPQM_Status_Invalid` | Invalid |

### Tooltip 描述

| Key | 英文 |
| --- | --- |
| `MAPQM_Tip_Undiscovered` | Quest location not revealed yet |
| `MAPQM_Tip_Revealed` | Quest revealed, ready to accept |
| `MAPQM_Tip_Ongoing` | Quest in progress |
| `MAPQM_Tip_Success` | Quest completed |
| `MAPQM_Tip_Failed` | Quest failed |
| `MAPQM_Tip_Expired` | Offer expired |
| `MAPQM_Tip_Invalid` | Quest invalidated |
| `MAPQM_Tip_Unknown` | Outcome unknown |

## 补译方法

1. 复制一个现有语言目录（如 `Languages/English/`），改成目标 RimWorld
   语言目录名（与游戏自带语言目录名一致）。
2. 翻译所有译文，Key 保持原样不改。
3. 每个语言文件的 13 个 Key 必须一致；某文件缺 Key 或重复 Key，CI 校验会失败。

当前语言缺少某个 Key 时，RimWorld 会回退到英文条目。
