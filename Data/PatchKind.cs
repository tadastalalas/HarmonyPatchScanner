namespace HarmonyPatchScanner.Data;

internal enum PatchKind
{
    Prefix,
    Postfix,
    Transpiler,
    Finalizer,
    InnerPrefix,
    InnerPostfix
}
