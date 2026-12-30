namespace HarmonyPatchScanner.Reporting;

internal sealed class ModuleSummary
{
    internal int Patches   { get; set; }
    internal int Conflicts { get; set; }
    internal int High      { get; set; }
    internal int Lints     { get; set; }
}
