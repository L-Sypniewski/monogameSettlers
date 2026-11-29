using System.Text.Json;
using Homestead.Client;
using Homestead.Simulation.Buildings;

namespace Homestead.Client.Tests;

/// <summary>
/// <see cref="UiLayout"/> against the repository's <c>data/ui.json</c>: it reads every key the file has (the load
/// itself fails on a key it requires but the file lacks), and the file has no key it ignores — the same drift gate
/// <c>LanguageTests</c> is for the texts.
/// </summary>
public class UiLayoutTests
{
    [Fact]
    public void Load_reads_every_key_of_ui_json()
    {
        var layout = UiLayout.Load();
        Assert.NotEmpty(layout.PanelTabs);
        Assert.NotEmpty(layout.Status);
        Assert.Equal(4, layout.Portraits.Peoples.Count);
    }

    [Fact]
    public void ui_json_has_no_key_ui_layout_ignores()
    {
        UiLayout.Load();
        var read = UiLayout.ReadPaths.Select(p => p.Split('.')[0]).Distinct().ToHashSet();
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(BuildingCatalog.DefaultDataDirectory, "ui.json")));
        var present = document.RootElement.EnumerateObject().Where(p => !p.Name.StartsWith('_')).Select(p => p.Name).ToHashSet();
        Assert.Empty(present.Except(read).Select(k => $"ui.json has a key UiLayout never reads: {k}"));
        Assert.Empty(read.Except(present).Select(k => $"UiLayout reads a key ui.json does not have: {k}"));
    }

    [Fact]
    public void typed_sections_match_ui_json_field_by_field()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(BuildingCatalog.DefaultDataDirectory, "ui.json")));
        var sections = document.RootElement.EnumerateObject().Where(p => !p.Name.StartsWith('_'))
            .Select(p => (p.Name, p.Value)).ToList();
        var mismatches = new List<string>();
        foreach (var property in typeof(UiLayout).GetProperties())
        {
            if (property.PropertyType.DeclaringType != typeof(UiLayout) || property.PropertyType.Name is "GuiRef" or "SettlerRef")
                continue;
            var section = sections.FirstOrDefault(s => string.Equals(s.Name, property.Name, StringComparison.OrdinalIgnoreCase));
            if (section.Name is null || section.Value.ValueKind != JsonValueKind.Object)
                continue;
            CheckFields(section.Name, property.PropertyType, section.Value, mismatches);
        }
        Assert.Empty(mismatches);
    }

    /// <summary>Field-level drift gate: every field of a typed record needs a ui.json key of its shape, and in sections
    /// whose record has no dynamic member every key needs a field. Maps and lists have data keys, GuiRef and SettlerRef
    /// name their keys per read site — both are exempt from the key side.</summary>
    private static bool CheckFields(string section, Type record, JsonElement json, List<string> mismatches)
    {
        bool fixedShape = true;
        var matched = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var props = json.EnumerateObject().Where(p => !p.Name.StartsWith('_')).Select(p => (p.Name, p.Value)).ToList();
        foreach (var field in record.GetProperties())
        {
            var type = Nullable.GetUnderlyingType(field.PropertyType) ?? field.PropertyType;
            bool perContext = type.Name is "GuiRef" or "SettlerRef";
            bool leaf = type == typeof(int) || type == typeof(float) || type == typeof(bool) || type == typeof(string)
                || type == typeof(int[]) || type.Name == "Rectangle";
            bool nested = !perContext && !leaf && type.DeclaringType == typeof(UiLayout);
            if (perContext || (!leaf && !nested))
            {
                fixedShape = false;
                continue;
            }
            var property = props.FirstOrDefault(p => string.Equals(p.Name, field.Name, StringComparison.OrdinalIgnoreCase));
            if (property.Name is null)
            {
                mismatches.Add($"{section}: the {record.Name} record has a field {field.Name} with no key in ui.json");
                fixedShape = false;
                continue;
            }
            matched.Add(property.Name);
            if (nested)
            {
                if (property.Value.ValueKind != JsonValueKind.Object)
                {
                    mismatches.Add($"{section}.{property.Name}: ui.json has a {property.Value.ValueKind}, but {type.Name} is an object record");
                    fixedShape = false;
                }
                else if (!CheckFields($"{section}.{property.Name}", type, property.Value, mismatches))
                    fixedShape = false;
                continue;
            }
            var kind = property.Value.ValueKind;
            bool ok = type == typeof(string) ? kind == JsonValueKind.String
                : type == typeof(bool) ? kind is JsonValueKind.True or JsonValueKind.False
                : type == typeof(int[]) ? kind == JsonValueKind.Array && property.Value.EnumerateArray().All(e => e.ValueKind == JsonValueKind.Number)
                : type.Name == "Rectangle" ? kind == JsonValueKind.Array && property.Value.GetArrayLength() == 4
                    && property.Value.EnumerateArray().All(e => e.ValueKind == JsonValueKind.Number)
                : kind == JsonValueKind.Number;
            if (!ok)
                mismatches.Add($"{section}.{property.Name}: ui.json has a {kind} value where the {type.Name} field expects another shape");
        }
        if (fixedShape)
            mismatches.AddRange(json.EnumerateObject().Where(p => !p.Name.StartsWith('_') && !matched.Contains(p.Name))
                .Select(p => $"{section}.{p.Name}: ui.json has a key the {record.Name} record ignores"));
        return fixedShape;
    }
}
