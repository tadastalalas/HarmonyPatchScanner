namespace HarmonyPatchScanner.Data;

/// <summary>
/// How Harmony's PatchSorter treats one [HarmonyBefore]/[HarmonyAfter] id.
/// Binding happens only among patches of the same kind on the same method, by exact owner string.
/// </summary>
internal enum HintStatus
{
    Bound,
    Cyclic,
    OwnerHasOtherKindHere,
    OwnerLoadedNotHere,
    OwnerNotLoaded,
    CaseMismatch
}
