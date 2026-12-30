using System;
using System.Collections.Generic;
using HarmonyPatchScanner.Core;
using HarmonyPatchScanner.Data;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;

namespace HarmonyPatchScanner.Mcm;

// Compiled into HarmonyPatchScanner.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id: changing it resets every player's saved settings.
    private const string SettingsId = "HarmonyPatchScannerSettings";
    private const string SaveFormat = "json2";

    // Shared by all instances: MCM makes copies of the settings, and the list of mods is the same for each of them.
    private static Dropdown<ModuleWrapper> _moduleDropdown = new([ModuleWrapper.Placeholder()], 0);

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    #region Actions
    [SettingPropertyButton(Texts.Ids.ScanPatches, Content = Texts.Ids.ScanPatchesButton, Order = 0, RequireRestart = false, HintText = Texts.Ids.ScanPatchesHint)]
    [SettingPropertyGroup(Texts.Ids.GroupActions, GroupOrder = 0)]
    public Action ScanPatches { get; set; } = PatchScanner.ScanAndLog;

    [SettingPropertyButton(Texts.Ids.FindDuplicates, Content = Texts.Ids.FindDuplicatesButton, Order = 1, RequireRestart = false, HintText = Texts.Ids.FindDuplicatesHint)]
    [SettingPropertyGroup(Texts.Ids.GroupActions, GroupOrder = 0)]
    public Action FindDuplicates { get; set; } = ConflictScanner.FindDuplicatePatches;
    #endregion

    #region Analysis
    [SettingPropertyBool(Texts.Ids.AnalyzePrefixReturns, Order = 0, RequireRestart = false, HintText = Texts.Ids.AnalyzePrefixReturnsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAnalysis, GroupOrder = 1)]
    public bool AnalyzePrefixReturns { get; set; } = ModConfiguration.AnalyzePrefixReturnsDefault;

    [SettingPropertyBool(Texts.Ids.DeepTranspilerAnalysis, Order = 1, RequireRestart = false, HintText = Texts.Ids.DeepTranspilerAnalysisHint)]
    [SettingPropertyGroup(Texts.Ids.GroupAnalysis, GroupOrder = 1)]
    public bool DeepTranspilerAnalysis { get; set; } = ModConfiguration.DeepTranspilerAnalysisDefault;
    #endregion

    #region Filters
    [SettingPropertyBool(Texts.Ids.ExcludeCommonLifecycleMethods, Order = 0, RequireRestart = false, HintText = Texts.Ids.ExcludeCommonLifecycleMethodsHint)]
    [SettingPropertyGroup(Texts.Ids.GroupFilters, GroupOrder = 2)]
    public bool ExcludeCommonLifecycleMethods { get; set; } = ModConfiguration.ExcludeCommonLifecycleMethodsDefault;

    [SettingPropertyBool(Texts.Ids.ExcludeCommunityLibraries, Order = 1, RequireRestart = false, HintText = Texts.Ids.ExcludeCommunityLibrariesHint)]
    [SettingPropertyGroup(Texts.Ids.GroupFilters, GroupOrder = 2)]
    public bool ExcludeCommunityLibraries { get; set; } = ModConfiguration.ExcludeCommunityLibrariesDefault;
    #endregion

    #region Module scanner
    [SettingPropertyDropdown(Texts.Ids.SelectedModule, Order = 0, RequireRestart = false, HintText = Texts.Ids.SelectedModuleHint)]
    [SettingPropertyGroup(Texts.Ids.GroupModuleScanner, GroupOrder = 3)]
    public Dropdown<ModuleWrapper> SelectedModule
    {
        get => _moduleDropdown;
        set => _moduleDropdown = value;
    }

    [SettingPropertyButton(Texts.Ids.ScanSelectedModule, Content = Texts.Ids.ScanSelectedModuleButton, Order = 1, RequireRestart = false, HintText = Texts.Ids.ScanSelectedModuleHint)]
    [SettingPropertyGroup(Texts.Ids.GroupModuleScanner, GroupOrder = 3)]
    public Action ScanSelectedModule { get; set; } = ModuleScanner.ScanSelectedModule;
    #endregion

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 4)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;

    internal static string? SelectedModuleId => _moduleDropdown?.SelectedValue?.ModuleId;

    // The first entry is selected again after this.
    internal static void RefreshModuleDropdown(IReadOnlyList<(string ModuleId, string ModuleName)> modules)
    {
        List<ModuleWrapper> items = [ModuleWrapper.Placeholder()];
        foreach ((string id, string name) in modules)
            items.Add(new ModuleWrapper(id, name));
        _moduleDropdown = new Dropdown<ModuleWrapper>(items, 0);
    }
}
