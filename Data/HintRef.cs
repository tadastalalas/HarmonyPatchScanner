namespace HarmonyPatchScanner.Data;

internal sealed class HintRef
{
    internal HintKind Kind { get; }
    internal string OwnerId { get; }
    internal HintStatus Status { get; set; } = HintStatus.OwnerNotLoaded;
    /// <summary>For CaseMismatch: the owner id that exists with different casing.</summary>
    internal string? Suggestion { get; set; }

    internal HintRef(HintKind kind, string ownerId)
    {
        Kind    = kind;
        OwnerId = ownerId;
    }
}
