using HarmonyPatchScanner.Core;

namespace HarmonyPatchScanner.Mcm;

/// <summary>One entry of the MCM dropdown "Select Module". MCM shows what ToString returns.</summary>
internal sealed class ModuleWrapper
{
    /// <summary>Null for the first entry, "-- Select a module --".</summary>
    internal string? ModuleId { get; }

    private readonly string _moduleName;

    internal ModuleWrapper(string? moduleId, string moduleName)
    {
        ModuleId    = moduleId;
        _moduleName = moduleName;
    }

    internal static ModuleWrapper Placeholder() => new(null, string.Empty);

    // Every new entry for the same mod counts as the same value.
    public override int GetHashCode() => ModuleId?.GetHashCode() ?? 0;

    public override string ToString() => ModuleId == null ? Texts.SelectModulePlaceholder.ToString() : $"{_moduleName} ({ModuleId})";
}
