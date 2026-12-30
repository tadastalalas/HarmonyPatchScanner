namespace HarmonyPatchScanner.Reporting;

internal sealed class FullSummary
{
    internal int Mods    { get; set; }
    internal int Patches { get; set; }
    internal int Shared  { get; set; }
    internal int High    { get; set; }
}
