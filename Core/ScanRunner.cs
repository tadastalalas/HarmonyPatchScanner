using System;
using System.IO;
using HarmonyPatchScanner.Analysis;
using HarmonyPatchScanner.Data;
using HarmonyPatchScanner.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace HarmonyPatchScanner.Core;

/// <summary>Shared by the three scans (MCM buttons and console commands): options, scan, save, message on screen.</summary>
internal static class ScanRunner
{
    private static ScanOptions Options() => new()
    {
        ExcludeLifecycle          = ModSettings.ExcludeCommonLifecycleMethods,
        ExcludeCommunityLibraries = ModSettings.ExcludeCommunityLibraries,
        AnalyzePrefixReturns      = ModSettings.AnalyzePrefixReturns,
        DeepTranspilerAnalysis    = ModSettings.DeepTranspilerAnalysis
    };

    internal static ScanModel Scan()
    {
        // Without MCM: a change in ModConfiguration.xml counts for the next scan, no restart needed.
        ModSettings.Reload();

        ScanModel model = PatchCollector.Scan(Options());
        (model.Context, model.ContextFolder) = ScanContext();
        if (ModSettings.LoggingEnabled)
            HpsLog.Debug($"Scanned from {model.Context}: {model.Targets.Count} patched methods, {model.Errors.Count} problems, exact order: {model.OrderIsExact}, Harmony {model.HarmonyVersion}.");
        return model;
    }

    // Patches applied on campaign start or per mission only exist from that state on, so each context
    // gets its own folder under logs/ and the user can keep all three scans side by side.
    private static (string Label, string Folder) ScanContext()
    {
        bool campaign = Campaign.Current != null;
        bool mission  = Mission.Current != null;
        if (mission)  return (campaign ? "mission (campaign running)" : "mission (no campaign)", "mission");
        if (campaign) return ("campaign", "campaign");
        return ("main menu", "mainmenu");
    }

    internal static string Save(ScanModel model, string fileName, string text)
    {
        string path = FileHelper.GetOutputPath(model.ContextFolder, fileName);
        File.WriteAllText(path, text);
        return path;
    }

    /// <summary>Shows the text on screen and returns it, for the console.</summary>
    internal static string Message(TextObject text, Color color)
    {
        string line = text.ToString();
        InformationManager.DisplayMessage(new InformationMessage(line, color));
        return line;
    }

    /// <summary>Runs one scan and returns its message. <paramref name="failed"/> makes the message from the error.</summary>
    internal static string Run(Func<string> scan, Func<string, TextObject> failed)
    {
        try
        {
            return scan();
        }
        catch (Exception ex)
        {
            HpsLog.Error("The scan failed.", ex);
            return Message(failed($"{ex.GetType().Name}: {ex.Message}"), Colors.Red);
        }
    }
}
