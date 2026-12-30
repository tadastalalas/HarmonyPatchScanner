namespace HarmonyPatchScanner.Analysis;

/// <summary>Mirrors HarmonyLib.InjectionType (internal in Harmony).</summary>
internal enum InjectionType
{
    Unknown,
    Instance,
    OriginalMethod,
    ArgsArray,
    Result,
    ResultRef,
    State,
    Exception,
    RunOriginal
}
