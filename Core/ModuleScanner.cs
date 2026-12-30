using System;
using System.IO;
using System.Text;
using HarmonyPatchScanner.Data;
using HarmonyPatchScanner.Reporting;
using TaleWorlds.Library;

namespace HarmonyPatchScanner.Core;

/// <summary>MCM button "Scan Module" and console command hps.scan_module → ModuleScan_{module}.txt for one mod.</summary>
internal static class ModuleScanner
{
    // The mod chosen in the MCM dropdown.
    internal static void ScanSelectedModule() => Scan(McmBridge.Current?.SelectedModuleId());

    internal static string Scan(string? moduleId) => ScanRunner.Run(() =>
    {
        if (moduleId is not { Length: > 0 })
            return ScanRunner.Message(Texts.SelectModuleFirst, Colors.Yellow);

        ScanModel model   = ScanRunner.Scan();
        string moduleName = ModuleLoadOrderHelper.GetModuleName(moduleId);
        string text       = ModuleReport.Build(model, moduleId, out ModuleSummary s);
        string path       = ScanRunner.Save(model, $"ModuleScan_{SanitizeFileName(moduleName)}.txt", text);

        Color color = s.High > 0 ? Colors.Red : s.Conflicts > 0 || s.Lints > 0 ? Colors.Yellow : Colors.Green;
        return ScanRunner.Message(Texts.ModuleScanComplete(moduleName, s.Patches, s.Conflicts, s.High, s.Lints, path), color);
    }, Texts.ModuleScanFailed);

    private static string SanitizeFileName(string name)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        StringBuilder sb = new(name.Length);
        foreach (char c in name)
            sb.Append(Array.IndexOf(invalid, c) >= 0 ? '_' : c);
        return sb.ToString();
    }
}
