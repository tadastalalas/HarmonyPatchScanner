using HarmonyPatchScanner.Data;
using HarmonyPatchScanner.Reporting;
using TaleWorlds.Library;

namespace HarmonyPatchScanner.Core;

/// <summary>MCM button "Find Conflicts" and console command hps.find_conflicts → DuplicateHarmonyPatches.txt.</summary>
internal static class ConflictScanner
{
    internal static void FindDuplicatePatches() => Scan();

    internal static string Scan() => ScanRunner.Run(() =>
    {
        ScanModel model = ScanRunner.Scan();
        string text     = ConflictReport.Build(model, out ConflictSummary s);
        string path     = ScanRunner.Save(model, "DuplicateHarmonyPatches.txt", text);

        Color color = s.High > 0 ? Colors.Red : s.Medium > 0 ? Colors.Yellow : Colors.Green;
        return ScanRunner.Message(Texts.ConflictScanComplete(s.Total, s.High, s.Medium, s.Low, path), color);
    }, Texts.ConflictScanFailed);
}
