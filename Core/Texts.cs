using TaleWorlds.Localization;

namespace HarmonyPatchScanner.Core;

// The reports, the console and the log are English only and not in here.
internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    public static readonly TextObject SelectModulePlaceholder = new(Ids.SelectModulePlaceholder);
    #endregion

    #region Scan messages
    internal static TextObject ScanComplete(int mods, int patches, int shared, int high, string path) => new TextObject(Ids.ScanComplete)
        .SetTextVariable("MODS", mods).SetTextVariable("PATCHES", patches).SetTextVariable("SHARED", shared).SetTextVariable("HIGH", high).SetTextVariable("PATH", Plain(path));

    internal static TextObject ScanFailed(string error) => new TextObject(Ids.ScanFailed)
        .SetTextVariable("ERROR", Plain(error));

    internal static TextObject ConflictScanComplete(int total, int high, int medium, int low, string path) => new TextObject(Ids.ConflictScanComplete)
        .SetTextVariable("TOTAL", total).SetTextVariable("HIGH", high).SetTextVariable("MEDIUM", medium).SetTextVariable("LOW", low).SetTextVariable("PATH", Plain(path));

    internal static TextObject ConflictScanFailed(string error) => new TextObject(Ids.ConflictScanFailed)
        .SetTextVariable("ERROR", Plain(error));

    internal static TextObject ModuleScanComplete(string module, int patches, int shared, int high, int findings, string path) => new TextObject(Ids.ModuleScanComplete)
        .SetTextVariable("MODULE", Plain(module)).SetTextVariable("PATCHES", patches).SetTextVariable("SHARED", shared).SetTextVariable("HIGH", high).SetTextVariable("FINDINGS", findings).SetTextVariable("PATH", Plain(path));

    internal static TextObject ModuleScanFailed(string error) => new TextObject(Ids.ModuleScanFailed)
        .SetTextVariable("ERROR", Plain(error));

    public static readonly TextObject SelectModuleFirst = new(Ids.SelectModuleFirst);
    #endregion

    // The game reads { } in a value as a text variable and would leave it out.
    private static string Plain(string value) => value.Replace('{', '(').Replace('}', ')');

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=HPS_5GjcSW3}Harmony Patch Scanner";
        public const string GroupActions = "{=HPS_D6bfB2c}Actions";
        public const string ScanPatches = "{=HPS_DMaEmF8}Scan Harmony Patches";
        public const string ScanPatchesButton = "{=HPS_HN9LpIA}Scan Now";
        public const string ScanPatchesHint = "{=HPS_Jb4x0Ux}List every Harmony patch of every mod, grouped by mod, with what each patch can do. Saved to Modules/HarmonyPatchScanner/logs/<mainmenu|campaign|mission>/AllHarmonyPatches.txt depending on where you run it, so you can keep one scan per game state.";
        public const string FindDuplicates = "{=HPS_5XnFb25}Find Duplicate Patches";
        public const string FindDuplicatesButton = "{=HPS_kqPUlNm}Find Conflicts";
        public const string FindDuplicatesHint = "{=HPS_RKjs1Tv}Find methods patched by more than one mod, show the exact execution order and explain what interferes. Saved to logs/<mainmenu|campaign|mission>/DuplicateHarmonyPatches.txt.";
        public const string GroupAnalysis = "{=HPS_sg1jRNN}Analysis";
        public const string AnalyzePrefixReturns = "{=HPS_o6INzNF}Analyze Prefix Return Values";
        public const string AnalyzePrefixReturnsHint = "{=HPS_D45M95O}Read the IL of every bool prefix to tell whether it always returns true, always returns false, or decides at runtime. Read-only; nothing is executed.";
        public const string DeepTranspilerAnalysis = "{=HPS_RmMFAHm}Deep Transpiler Analysis";
        public const string DeepTranspilerAnalysisHint = "{=HPS_XKUgZJJ}Re-apply each method's transpiler chain step by step to see what every transpiler really changes and to catch transpilers that change nothing (missing anchor) or throw. This executes mod transpiler code again; well-written transpilers are side-effect free, badly written ones may log or misbehave.";
        public const string GroupFilters = "{=HPS_ot6FYkS}Filters";
        public const string ExcludeCommonLifecycleMethods = "{=HPS_azZjUPS}Exclude Common Lifecycle Methods";
        public const string ExcludeCommonLifecycleMethodsHint = "{=HPS_iDZQkJh}Hide patches on SubModule lifecycle hooks (OnSubModuleLoad, OnGameStart, OnApplicationTick, ...). Libraries patch these on every mod's SubModule class, which only adds noise.";
        public const string ExcludeCommunityLibraries = "{=HPS_mvKsZbj}Exclude Community Libraries";
        public const string ExcludeCommunityLibrariesHint = "{=HPS_JXJM8tu}Hide patches from Harmony, BetterExceptionWindow, ButterLib, UIExtenderEx and Mod Configuration Menu v5. They still appear inside a method's execution flow when that method is also patched by your mods, so the order shown stays truthful.";
        public const string GroupModuleScanner = "{=HPS_9Nyjzj1}Module Scanner";
        public const string SelectedModule = "{=HPS_dQdls4U}Select Module";
        public const string SelectedModuleHint = "{=HPS_vv3jimx}Select a loaded mod module to scan its Harmony patches in isolation.";
        public const string SelectModulePlaceholder = "{=HPS_O5NKyNf}-- Select a module --";
        public const string ScanSelectedModule = "{=HPS_AyRKW9v}Scan Selected Module";
        public const string ScanSelectedModuleButton = "{=HPS_Ap5JOIq}Scan Module";
        public const string ScanSelectedModuleHint = "{=HPS_jumGTOc}Everything about one mod: its patches, the methods it shares with other mods (with your patches marked), and problems in its own patches. Saved to logs/<mainmenu|campaign|mission>/ModuleScan_<name>.txt.";
        public const string GroupTechnical = "{=HPS_wVTyPrd}Technical settings";
        public const string LoggingEnabled = "{=HPS_JOLwtrt}Logging for debugging";
        public const string LoggingEnabledHint = "{=HPS_mrsnNWM}Logging for debugging (English only). [Default: disabled]";
        #endregion

        #region Scan messages
        public const string ScanComplete = "{=HPS_Tn0hqUH}Scan complete: {MODS} mods, {PATCHES} patches, {SHARED} shared methods ({HIGH} high risk). Saved to {PATH}";
        public const string ScanFailed = "{=HPS_DTWUfGD}Scan failed: {ERROR}";
        public const string ConflictScanComplete = "{=HPS_P9LGyAB}Conflict scan complete: {TOTAL} shared methods — {HIGH} high, {MEDIUM} medium, {LOW} low. Saved to {PATH}";
        public const string ConflictScanFailed = "{=HPS_jh0JsUN}Conflict scan failed: {ERROR}";
        public const string ModuleScanComplete = "{=HPS_CAEvAjf}{MODULE}: {PATCHES} patches, {SHARED} shared methods ({HIGH} high risk), {FINDINGS} own-patch findings. Saved to {PATH}";
        public const string ModuleScanFailed = "{=HPS_f6xsqAh}Module scan failed: {ERROR}";
        public const string SelectModuleFirst = "{=HPS_SXX7I8J}Please select a module from the dropdown first.";
        #endregion
    }
}
