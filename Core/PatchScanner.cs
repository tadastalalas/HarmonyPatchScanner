using HarmonyPatchScanner.Data;
using HarmonyPatchScanner.Reporting;
using TaleWorlds.Library;

namespace HarmonyPatchScanner.Core;

/// <summary>MCM button "Scan Now" and console command hps.scan_all → AllHarmonyPatches.txt.</summary>
internal static class PatchScanner
{
    internal static void ScanAndLog() => Scan();

    internal static string Scan() => ScanRunner.Run(() =>
    {
        ScanModel model = ScanRunner.Scan();
        string text     = FullReport.Build(model, out FullSummary s);
        string path     = ScanRunner.Save(model, "AllHarmonyPatches.txt", text);

        return ScanRunner.Message(Texts.ScanComplete(s.Mods, s.Patches, s.Shared, s.High, path), s.High > 0 ? Colors.Yellow : Colors.Green);
    }, Texts.ScanFailed);
}
