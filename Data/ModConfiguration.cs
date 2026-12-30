namespace HarmonyPatchScanner.Data;

// Shape of ModConfiguration.xml and the only place where defaults live (MCMSettings uses them too).
public class ModConfiguration
{
    public const bool AnalyzePrefixReturnsDefault = true;
    public const bool DeepTranspilerAnalysisDefault = false;
    public const bool ExcludeCommonLifecycleMethodsDefault = true;
    public const bool ExcludeCommunityLibrariesDefault = true;
    public const bool LoggingEnabledDefault = false;

    public AnalysisSection Analysis { get; set; } = new();

    public FiltersSection Filters { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    public class AnalysisSection
    {
        public bool AnalyzePrefixReturns { get; set; } = AnalyzePrefixReturnsDefault;
        public bool DeepTranspilerAnalysis { get; set; } = DeepTranspilerAnalysisDefault;
    }

    public class FiltersSection
    {
        public bool ExcludeCommonLifecycleMethods { get; set; } = ExcludeCommonLifecycleMethodsDefault;
        public bool ExcludeCommunityLibraries { get; set; } = ExcludeCommunityLibrariesDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
