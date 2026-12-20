using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// The one place that turns game data into tooltip text
public static class TooltipBuilder
{
    private const string Good = "#7ddc7d";
    private const string Bad = "#e07070";
    private const string Muted = "#9aa5a8";

    public static TooltipContent ForItem(ItemDefinition item, string actionLabel = null, Action action = null)
    {
        var c = new TooltipContent { title = NameOf(item), actionLabel = actionLabel, action = action };

        var body = new StringBuilder();
        if (!string.IsNullOrEmpty(item.description)) body.Append(item.description);
        AppendSection(body, "Abilities", AbilityEntries(item.abilities));
        c.body = body.ToString();

        foreach (var b in item.statBonuses)
            c.lines.Add(new TooltipLine { label = StatName(b.stat), value = BonusText(b) });

        return c;
    }

    // Works for roster units and enemies alike: base definition plus whatever items they carry
    public static TooltipContent ForUnit(UnitDefinition def, IEnumerable<ItemDefinition> items, string subtitle = null, float statScale = 1f)
    {
        var c = new TooltipContent { title = NameOf(def), subtitle = subtitle };
        var equipped = new List<ItemDefinition>();
        if (items != null)
            foreach (var item in items)
                if (item != null) equipped.Add(item);

        // Same math the sim uses, so the numbers shown are the numbers fought with
        var stats = new UnitStats(def.baseStats, statScale);
        foreach (var item in equipped)
            foreach (var b in item.statBonuses)
                stats.AddModifier(new StatModifier(b.stat, b.type, b.value, item));

        foreach (StatType s in Enum.GetValues(typeof(StatType)))
        {
            float final = stats.GetFinal(s);
            c.lines.Add(new TooltipLine { label = StatName(s), value = StatWithDelta(s, final, def.baseStats.Get(s)) });
        }

        var body = new StringBuilder();
        AppendSection(body, "Abilities", AbilityEntries(def.abilities));

        var itemEntries = new List<string>();
        foreach (var item in equipped) itemEntries.Add(NameOf(item));
        AppendSection(body, "Items", itemEntries);

        c.body = body.ToString();
        return c;
    }

    // "- entry" lines under a muted header
    private static void AppendSection(StringBuilder sb, string header, List<string> entries)
    {
        if (entries.Count == 0) return;

        if (sb.Length > 0) sb.Append("\n\n");
        sb.Append(Colored(Muted, header));
        foreach (var entry in entries) sb.Append("\n- ").Append(entry);
    }

    private static List<string> AbilityEntries(IEnumerable<AbilityDefinition> abilities)
    {
        var list = new List<string>();
        foreach (var a in abilities)
        {
            if (a == null) continue;

            string entry = "<b>" + NameOf(a) + "</b>";
            if (!string.IsNullOrEmpty(a.description)) entry += ": " + a.description;
            list.Add(entry);
        }
        return list;
    }

    // Falls back to the asset's own name if Display Name was left empty
    private static string NameOf(UnitDefinition d) => string.IsNullOrEmpty(d.displayName) ? d.name : d.displayName;
    private static string NameOf(ItemDefinition d) => string.IsNullOrEmpty(d.displayName) ? d.name : d.displayName;
    private static string NameOf(AbilityDefinition d) => string.IsNullOrEmpty(d.displayName) ? d.name : d.displayName;

    private static string BonusText(StatBonus b)
    {
        string text;
        bool positive;

        switch (b.type)
        {
            case ModifierType.Flat:
                positive = b.value >= 0f;
                text = (positive ? "+" : "-") + StatValue(b.stat, Mathf.Abs(b.value));
                break;
            case ModifierType.PercentAdd:
                positive = b.value >= 0f;
                text = (positive ? "+" : "-") + Pct(Mathf.Abs(b.value));
                break;
            default:   // PercentMult
                positive = b.value >= 1f;
                text = "x" + Num(b.value);
                break;
        }
        return Colored(positive ? Good : Bad, text);
    }

    private static string StatName(StatType s)
    {
        switch (s)
        {
            case StatType.MaxHP: return "Max HP";
            case StatType.AttackDamage: return "Attack Damage";
            case StatType.AttackSpeed: return "Attack Speed";
            case StatType.MoveSpeed: return "Move Speed";
            case StatType.AttackRange: return "Attack Range";
            case StatType.Armor: return "Armor";
            case StatType.Lifesteal: return "Lifesteal";
            default: return s.ToString();
        }
    }

    private static string StatValue(StatType s, float v) => s == StatType.Lifesteal ? Pct(v) : Num(v);
    private static string Num(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    private static string Pct(float v) => Num(v * 100f) + "%";
    private static string Colored(string color, string text) => $"<color={color}>{text}</color>";

    public static TooltipContent ForLiveUnit(Unit unit)
    {
        var def = unit.Definition;
        string subtitle = unit.Team == Team.Enemy ? "Enemy" : null;
        if (!unit.IsAlive) subtitle = subtitle == null ? "Defeated" : subtitle + " (defeated)";

        var c = new TooltipContent { title = NameOf(def), subtitle = subtitle };

        c.lines.Add(new TooltipLine
        {
            label = "HP",
            value = $"{Num(Mathf.Ceil(unit.CurrentHP))} / {Num(unit.MaxHP)}"
        });

        // Straight from the sim's stats, so buffs gained mid-fight show up too
        foreach (StatType s in Enum.GetValues(typeof(StatType)))
            c.lines.Add(new TooltipLine { label = StatName(s), value = StatWithDelta(s, unit.Stats.GetFinal(s), def.baseStats.Get(s)) });

        var body = new StringBuilder();
        AppendSection(body, "Abilities", AbilityEntries(def.abilities));

        var itemEntries = new List<string>();
        foreach (var equipped in unit.Equipped) itemEntries.Add(NameOf(equipped.Item));
        AppendSection(body, "Items", itemEntries);

        c.body = body.ToString();
        return c;
    }

    private static string StatWithDelta(StatType s, float final, float baseValue)
    {
        string value = StatValue(s, final);
        float delta = final - baseValue;

        if (Mathf.Abs(delta) > 0.001f)
        {
            string sign = delta > 0f ? "+" : "-";
            value += " " + Colored(delta > 0f ? Good : Bad, $"({sign}{StatValue(s, Mathf.Abs(delta))})");
        }
        return value;
    }
}