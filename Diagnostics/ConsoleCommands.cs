using System.Collections.Generic;
using System.Text;
using HarmonyPatchScanner.Core;
using TaleWorlds.Library;

namespace HarmonyPatchScanner.Diagnostics;

// Commands for the developer console. They do the same as the MCM buttons, and are the only way to scan without MCM.
internal static class ConsoleCommands
{
    private const string Group = "hps";
    private const string ScanModuleCommand = "scan_module";

    // hps.scan_all
    [CommandLineFunctionality.CommandLineArgumentFunction("scan_all", Group)]
    public static string ScanAll(List<string> args) => PatchScanner.Scan();

    // hps.find_conflicts
    [CommandLineFunctionality.CommandLineArgumentFunction("find_conflicts", Group)]
    public static string FindConflicts(List<string> args) => ConflictScanner.Scan();

    // hps.scan_module <module id or name>
    [CommandLineFunctionality.CommandLineArgumentFunction(ScanModuleCommand, Group)]
    public static string ScanModule(List<string> args)
    {
        string wanted = string.Join(" ", args).Trim();
        return ModuleLoadOrderHelper.FindModuleId(wanted) is { } moduleId ? ModuleScanner.Scan(moduleId) : Usage(wanted);
    }

    private static string Usage(string wanted)
    {
        StringBuilder text = new();
        if (wanted.Length > 0) text.Append("No loaded module has the id or name '").Append(wanted).Append("'.\n");
        text.Append("Usage: ").Append(Group).Append('.').Append(ScanModuleCommand).Append(" <module id>\nLoaded mods:");
        foreach ((string id, string name) in ModuleLoadOrderHelper.GetCustomModules())
            text.Append("\n  ").Append(id).Append("  (").Append(name).Append(')');
        return text.ToString();
    }
}
