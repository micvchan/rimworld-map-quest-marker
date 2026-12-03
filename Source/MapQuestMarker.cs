using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using UnityEngine;

namespace MapQuestMarker;

[StaticConstructorOnStartup]
public static class Bootstrap
{
    public const string PackageId = "micvchan.mapquestmarker";

    static Bootstrap()
    {
        Harmony harmony = new Harmony(PackageId);
        harmony.PatchAll(Assembly.GetExecutingAssembly());
        Log.Message("[Map Quest Marker] patched " + PackageId);
    }
}

/// <summary>
/// 在交易 / 商队·运输舱装载列表的物品行上，给「读完会揭示任务地点」的地图书打上任务状态标。
/// 挂点 TransferableUIUtility.DrawTransferableInfo 同时被交易窗口与单向装载窗口调用，补一处即可。
/// 同一行堆叠多本不同任务的书时，逐本解析：行内按优先级突出最该关注的状态，悬停列出整堆每一本。
/// 所有面向玩家的文字走 Languages Keyed 翻译（前缀 MAPQM_），本类只持有 LangKey。
/// </summary>
[HarmonyPatch(typeof(TransferableUIUtility), nameof(TransferableUIUtility.DrawTransferableInfo))]
public static class DrawTransferableInfoPatch
{
    // GiveQuest doer 类型与私有 quest 字段按名反射解析一次；两版签名一致，改名/删除时这里落空并记警告。
    private static readonly Type GiveQuestDoerType = AccessTools.TypeByName("RimWorld.BookOutcomeDoer_GiveQuest");
    private static readonly FieldInfo QuestField = GiveQuestDoerType == null
        ? null
        : AccessTools.Field(GiveQuestDoerType, "quest");

    private static readonly Dictionary<Type, FieldInfo[]> ThingsFieldCache = new();

    private static bool resolutionWarned;

    private static readonly Color Green = new Color(0.55f, 0.95f, 0.55f);
    private static readonly Color Blue = new Color(0.72f, 0.84f, 1f);
    private static readonly Color Gray = new Color(0.62f, 0.62f, 0.62f);

    private sealed class Entry
    {
        public Quest Quest;
        public string LabelKey;
        public string TipKey;
        public Color Color;
        public int Priority;

        public string Label => Translator.Translate(LabelKey);
        public string TipStatus => Translator.Translate(TipKey);
    }

    public static void Postfix(Transferable trad, Rect idRect, Color labelColor)
    {
        if (QuestField == null)
        {
            WarnOnce("Could not resolve BookOutcomeDoer_GiveQuest.quest field; quest marker disabled.");
            return;
        }
        try
        {
            DrawMarker(trad, idRect);
        }
        catch (Exception e)
        {
            WarnOnce("Marker draw exception: " + e);
        }
    }

    private static void WarnOnce(string msg)
    {
        if (resolutionWarned) return;
        resolutionWarned = true;
        Log.Warning("[Map Quest Marker] " + msg);
    }

    private static void DrawMarker(Transferable trad, Rect idRect)
    {
        if (trad == null || !trad.IsThing || !trad.HasAnyThing) return;

        List<Entry> entries = CollectEntries(trad);
        // 没有任务书，或整堆都还没揭示出任务地点，不加标。
        Entry main = entries.OrderByDescending(e => e.Priority).FirstOrDefault();
        if (main == null || main.Priority == 0) return;

        float textWidth = Text.CalcSize(main.Label).x;
        const float pad = 6f;
        Rect labelRect = new Rect(idRect.xMax - pad - textWidth, idRect.y, textWidth, idRect.height);

        Text.Anchor = TextAnchor.MiddleRight;
        GUI.color = main.Color;
        Widgets.Label(labelRect, main.Label);
        GUI.color = Color.white;
        Text.Anchor = TextAnchor.MiddleLeft;

        List<Entry> ordered = entries.OrderByDescending(e => e.Priority).ToList();
        // 命中区用整行：右侧短文字太窄，鼠标不容易落在上面。uniqueId 由 trad 派生，跨帧稳定。
        int tipId = trad.GetHashCode() ^ 0x5173;
        TipSignal tip = new TipSignal(() => BuildTip(ordered), tipId);
        TooltipHandler.TipRegion(idRect, tip);
    }

    private static List<Entry> CollectEntries(Transferable trad)
    {
        var entries = new List<Entry>();
        // 反射列表与回退代表物可能是同一本，先按物品引用去重，避免整本书被解析两遍。
        var seenThings = new HashSet<Thing>();
        foreach (Thing thing in AllThings(trad))
        {
            if (thing == null || !seenThings.Add(thing)) continue;
            Entry entry = ResolveBook(thing);
            if (entry != null) entries.Add(entry);
        }

        // 同一任务在一堆里有多本副本时，tooltip 只列一条；按优先级保留最先遇到的状态。
        var seenQuests = new HashSet<Quest>();
        var dedup = new List<Entry>();
        foreach (Entry e in entries.OrderByDescending(e => e.Priority))
        {
            if (e.Quest != null && !seenQuests.Add(e.Quest)) continue;
            dedup.Add(e);
        }
        return dedup;
    }

    private static IEnumerable<Thing> AllThings(Transferable trad)
    {
        foreach (FieldInfo f in GetThingsFields(trad.GetType()))
        {
            if (f.GetValue(trad) is List<Thing> list)
            {
                foreach (Thing t in list)
                {
                    if (t != null) yield return t;
                }
            }
        }
        // 未知子类没有可反射的物品列表时，回退到代表物品，保证整行不失效。
        if (trad.AnyThing != null) yield return trad.AnyThing;
    }

    private static FieldInfo[] GetThingsFields(Type type)
    {
        if (!ThingsFieldCache.TryGetValue(type, out FieldInfo[] fields))
        {
            fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Where(f => f.FieldType == typeof(List<Thing>))
                .ToArray();
            ThingsFieldCache[type] = fields;
        }
        return fields;
    }

    private static Entry ResolveBook(Thing thing)
    {
        CompBook comp = thing.TryGetComp<CompBook>();
        if (comp == null) return null;

        foreach (BookOutcomeDoer doer in comp.Doers)
        {
            if (!GiveQuestDoerType.IsInstanceOfType(doer)) continue;
            Quest quest = QuestField.GetValue(doer) as Quest;
            if (quest == null)
            {
                return new Entry
                {
                    LabelKey = "MAPQM_Status_Undiscovered",
                    TipKey = "MAPQM_Tip_Undiscovered",
                    Color = Gray,
                    Priority = 0
                };
            }
            return Describe(quest);
        }
        return null;
    }

    private static Entry Describe(Quest quest)
    {
        switch (quest.State)
        {
            case QuestState.EndedSuccess:
                return new Entry
                {
                    Quest = quest,
                    LabelKey = "MAPQM_Status_Success",
                    TipKey = "MAPQM_Tip_Success",
                    Color = Blue,
                    Priority = 2
                };
            case QuestState.EndedFailed:
                return new Entry
                {
                    Quest = quest,
                    LabelKey = "MAPQM_Status_Invalid",
                    TipKey = "MAPQM_Tip_Failed",
                    Color = Gray,
                    Priority = 1
                };
            case QuestState.EndedOfferExpired:
                return new Entry
                {
                    Quest = quest,
                    LabelKey = "MAPQM_Status_Invalid",
                    TipKey = "MAPQM_Tip_Expired",
                    Color = Gray,
                    Priority = 1
                };
            case QuestState.EndedInvalid:
                return new Entry
                {
                    Quest = quest,
                    LabelKey = "MAPQM_Status_Invalid",
                    TipKey = "MAPQM_Tip_Invalid",
                    Color = Gray,
                    Priority = 1
                };
            case QuestState.EndedUnknownOutcome:
                return new Entry
                {
                    Quest = quest,
                    LabelKey = "MAPQM_Status_Invalid",
                    TipKey = "MAPQM_Tip_Unknown",
                    Color = Gray,
                    Priority = 1
                };
            case QuestState.Ongoing:
                return new Entry
                {
                    Quest = quest,
                    LabelKey = "MAPQM_Status_Ongoing",
                    TipKey = "MAPQM_Tip_Ongoing",
                    Color = Green,
                    Priority = 4
                };
            default:
                return new Entry
                {
                    Quest = quest,
                    LabelKey = "MAPQM_Status_Revealed",
                    TipKey = "MAPQM_Tip_Revealed",
                    Color = Green,
                    Priority = 3
                };
        }
    }

    private static string BuildTip(List<Entry> ordered)
    {
        if (ordered.Count == 1)
        {
            Entry e = ordered[0];
            return e.Quest != null ? e.Quest.name + "\n" + e.TipStatus : e.TipStatus;
        }
        return string.Join("\n", ordered.Select(e =>
            e.Quest != null ? $"[{e.Label}] {e.Quest.name}" : $"[{e.Label}]"));
    }
}
