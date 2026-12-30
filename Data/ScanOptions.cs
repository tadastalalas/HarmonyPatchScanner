namespace HarmonyPatchScanner.Data;

internal sealed class ScanOptions
{
    internal bool ExcludeLifecycle { get; set; }
    internal bool ExcludeCommunityLibraries { get; set; }
    internal bool AnalyzePrefixReturns { get; set; }
    internal bool DeepTranspilerAnalysis { get; set; }
}
