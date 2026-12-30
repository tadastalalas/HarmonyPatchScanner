using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyPatchScanner.Diagnostics;
using TaleWorlds.ModuleManager;

namespace HarmonyPatchScanner.Core;

// The way to the settings in Mod Configuration Menu (MCM), which is optional.
// No type of this DLL may be built on an MCM type (base class, field, property, signature): the game reads all types of it at launch and stops
// when MCM is not installed. MCMSettings is therefore in HarmonyPatchScanner.MCM.dll (folder Mcm), which is loaded only when MCM is active.
internal abstract class McmBridge
{
    private const string McmModuleId = "Bannerlord.MBOptionScreen";
    private const string SettingsDllName = ModInfo.ModuleId + ".MCM.dll";
    private const string ReaderTypeName = "HarmonyPatchScanner.Mcm.McmSettingsReader";

    // null = MCM is not there, ModConfiguration.xml is used.
    internal static McmBridge? Current { get; private set; }

    // False when MCM knows no settings of this mod.
    internal abstract bool HasSettings();

    // Fills the dropdown "Select Module" with the mods that are loaded now.
    internal abstract void RefreshModuleDropdown(IReadOnlyList<(string ModuleId, string ModuleName)> modules);

    // null = the first entry, "-- Select a module --".
    internal abstract string? SelectedModuleId();

    internal abstract bool AnalyzePrefixReturns();

    internal abstract bool DeepTranspilerAnalysis();

    internal abstract bool ExcludeCommonLifecycleMethods();

    internal abstract bool ExcludeCommunityLibraries();

    internal abstract bool LoggingEnabled();

    // Called in SubModule.OnSubModuleLoad: MCM looks for settings classes only once, right before the main menu.
    internal static void Load()
    {
        if (Current != null || !ModuleHelper.IsModuleActive(McmModuleId)) return;

        try
        {
            string folder = Path.GetDirectoryName(typeof(McmBridge).Assembly.Location) ?? string.Empty;
            Type reader = Assembly.LoadFrom(Path.Combine(folder, SettingsDllName)).GetType(ReaderTypeName, throwOnError: true)!;
            Current = (McmBridge)Activator.CreateInstance(reader, nonPublic: true)!;
        }
        catch (Exception ex)
        {
            HpsLog.Warn(SettingsDllName + " could not be loaded. Using " + ModInfo.ConfigurationFileName + " instead. Reason: " + ex.GetType().Name + ": " + ex.Message);
        }
    }
}
