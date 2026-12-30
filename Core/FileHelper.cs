using System.IO;

namespace HarmonyPatchScanner.Core;

internal static class FileHelper
{
    /// <summary>Modules/HarmonyPatchScanner/logs/{subFolder}/{fileName}; creates the folder if needed.</summary>
    internal static string GetOutputPath(string subFolder, string fileName)
    {
        string folder = Path.Combine(ModInfo.ModuleRoot, ModInfo.LogFolderName, subFolder);
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, fileName);
    }
}
