using System;
using System.Collections.Generic;
using HarmonyPatchScanner.Diagnostics;
using TaleWorlds.Engine;
using TaleWorlds.ModuleManager;

namespace HarmonyPatchScanner.Core;

/// <summary>
/// Launcher positions from the game's own module list.
/// Utilities.GetModulesNames() returns the module ids in the order the player sorted them in the launcher, and
/// ModuleHelper.GetModuleInfos() keeps that order (GetModules/GetAllModules do not, they read a Dictionary).
/// </summary>
internal static class ModuleLoadOrderHelper
{
    // DLL name without extension (= Assembly.GetName().Name), or module id → 1-based launcher position
    private static Dictionary<string, int>? _orderByAssembly;

    // DLL name without extension (e.g. "0Harmony") → module id (e.g. "Bannerlord.Harmony")
    private static Dictionary<string, string>? _moduleIdByAssembly;

    // Module id → DLL names without extension
    private static Dictionary<string, HashSet<string>>? _assembliesByModuleId;

    private static List<(int Position, string ModuleId, string ModuleName)> _orderedModules = [];

    /// <summary>All loaded modules in launcher order (position is 1-based).</summary>
    internal static IReadOnlyList<(int Position, string ModuleId, string ModuleName)> OrderedModules => _orderedModules;

    internal static void Build()
    {
        _orderByAssembly      = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        _moduleIdByAssembly   = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        _assembliesByModuleId = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        _orderedModules       = [];

        try
        {
            List<ModuleInfo> infos = ModuleHelper.GetModuleInfos(Utilities.GetModulesNames());
            for (int i = 0; i < infos.Count; i++)
                Add(infos[i], i + 1, _orderByAssembly, _moduleIdByAssembly, _assembliesByModuleId);
        }
        catch (Exception ex)
        {
            // The reports show unknown launcher positions then.
            HpsLog.Warn($"The launcher order could not be read. Reason: {ex.GetType().Name}: {ex.Message}");
        }
    }

    private static void Add(ModuleInfo module, int position, Dictionary<string, int> orderByAssembly, Dictionary<string, string> moduleIdByAssembly,
        Dictionary<string, HashSet<string>> assembliesByModuleId)
    {
        _orderedModules.Add((position, module.Id, module.Name));

        HashSet<string> assemblies = new(StringComparer.OrdinalIgnoreCase);
        foreach (SubModuleInfo subModule in module.SubModules)
        {
            string? assemblyName = StripDllExtension(subModule.DLLName);
            if (assemblyName == null) continue;

            assemblies.Add(assemblyName);
            if (!orderByAssembly.ContainsKey(assemblyName)) orderByAssembly[assemblyName] = position;
            if (!moduleIdByAssembly.ContainsKey(assemblyName)) moduleIdByAssembly[assemblyName] = module.Id;
        }

        if (string.IsNullOrEmpty(module.Id)) return;

        assembliesByModuleId[module.Id] = assemblies;
        if (!orderByAssembly.ContainsKey(module.Id)) orderByAssembly[module.Id] = position;
    }

    /// <summary>True if a module with this id is loaded (case-insensitive).</summary>
    internal static bool IsKnownModule(string? moduleId)
    {
        if (string.IsNullOrEmpty(moduleId)) return false;
        foreach ((int _, string id, string _) in _orderedModules)
            if (string.Equals(id, moduleId, StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    /// <summary>The id of the loaded module with this id or name (case-insensitive), or null.</summary>
    internal static string? FindModuleId(string idOrName)
    {
        foreach ((int _, string id, string _) in _orderedModules)
            if (string.Equals(id, idOrName, StringComparison.OrdinalIgnoreCase))
                return id;
        foreach ((int _, string id, string name) in _orderedModules)
            if (string.Equals(name, idOrName, StringComparison.OrdinalIgnoreCase))
                return id;
        return null;
    }

    /// <summary>1-based launcher position of an assembly or module id, or null when unknown.</summary>
    internal static int? GetLauncherPosition(string? assemblyName) =>
        assemblyName != null && _orderByAssembly != null && _orderByAssembly.TryGetValue(assemblyName, out int position) ? position : null;

    /// <summary>Module id (e.g. "Bannerlord.Harmony") of an assembly (e.g. "0Harmony"), or null when unknown.</summary>
    internal static string? GetModuleId(string? assemblyName) =>
        assemblyName != null && _moduleIdByAssembly != null && _moduleIdByAssembly.TryGetValue(assemblyName, out string? id) ? id : null;

    /// <summary>True for the modules of TaleWorlds.</summary>
    internal static bool IsOfficialModule(string? moduleId)
    {
        if (string.IsNullOrEmpty(moduleId)) return false;
        foreach (string id in ModuleHelper.GetOfficialModuleIds())
            if (string.Equals(id, moduleId, StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    /// <summary>All loaded modules in launcher order, without the official ones and the community libraries.</summary>
    internal static List<(string ModuleId, string ModuleName)> GetCustomModules()
    {
        List<(string, string)> result = [];
        foreach ((int _, string id, string name) in _orderedModules)
            if (!IsOfficialModule(id) && !FilterHelper.IsCommunityLibrary(id))
                result.Add((id, name));
        return result;
    }

    /// <summary>DLL names (without extension) of a module, or null when the module is not known.</summary>
    internal static HashSet<string>? GetAssembliesForModule(string? moduleId) =>
        moduleId != null && _assembliesByModuleId != null && _assembliesByModuleId.TryGetValue(moduleId, out HashSet<string>? assemblies) ? assemblies : null;

    /// <summary>The name of a module, or its id when the name is not known.</summary>
    internal static string GetModuleName(string? moduleId)
    {
        if (moduleId is not { Length: > 0 }) return "Unknown";
        foreach ((int _, string id, string name) in _orderedModules)
            if (string.Equals(id, moduleId, StringComparison.OrdinalIgnoreCase))
                return name;
        return moduleId;
    }

    // "MyMod.dll" → "MyMod", "MyMod" → "MyMod"
    private static string? StripDllExtension(string? dllName)
    {
        if (dllName is not { Length: > 0 }) return null;
        string name = dllName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) ? dllName.Substring(0, dllName.Length - 4) : dllName;
        return name.Length > 0 ? name : null;
    }
}
