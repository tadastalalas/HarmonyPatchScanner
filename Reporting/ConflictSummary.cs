namespace HarmonyPatchScanner.Reporting;

internal sealed class ConflictSummary
{
    internal int Total  { get; set; }
    internal int High   { get; set; }
    internal int Medium { get; set; }
    internal int Low    { get; set; }
    internal int SameMod { get; set; }
}
