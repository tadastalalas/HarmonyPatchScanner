using System.Collections.Generic;
using HarmonyPatchScanner.Core;
using HarmonyPatchScanner.Data;

namespace HarmonyPatchScanner.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override void RefreshModuleDropdown(IReadOnlyList<(string ModuleId, string ModuleName)> modules) => MCMSettings.RefreshModuleDropdown(modules);

    internal override string? SelectedModuleId() => MCMSettings.SelectedModuleId;

    internal override bool AnalyzePrefixReturns() => MCMSettings.Instance?.AnalyzePrefixReturns ?? ModConfiguration.AnalyzePrefixReturnsDefault;

    internal override bool DeepTranspilerAnalysis() => MCMSettings.Instance?.DeepTranspilerAnalysis ?? ModConfiguration.DeepTranspilerAnalysisDefault;

    internal override bool ExcludeCommonLifecycleMethods() => MCMSettings.Instance?.ExcludeCommonLifecycleMethods ?? ModConfiguration.ExcludeCommonLifecycleMethodsDefault;

    internal override bool ExcludeCommunityLibraries() => MCMSettings.Instance?.ExcludeCommunityLibraries ?? ModConfiguration.ExcludeCommunityLibrariesDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
