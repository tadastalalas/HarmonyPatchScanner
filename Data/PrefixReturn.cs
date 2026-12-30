namespace HarmonyPatchScanner.Data;

/// <summary>What a prefix's bool return value looks like after reading its IL.</summary>
internal enum PrefixReturn
{
    NotBool,
    AlwaysTrue,
    AlwaysFalse,
    Conditional,
    Unknown
}
