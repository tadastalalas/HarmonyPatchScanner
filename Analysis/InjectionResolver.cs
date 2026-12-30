using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace HarmonyPatchScanner.Analysis;

/// <summary>
/// Resolves patch parameters the way MethodPatcherTools.OriginalParameters does:
/// parameter-level [HarmonyArgument] wins (with ArgumentMode.Original as the exact name of an original argument), then method/type-level [HarmonyArgument(original, newName)],
/// then the plain parameter name.
/// </summary>
internal static class InjectionResolver
{
    // The mode itself is internal in Harmony. With ArgumentMode.Original it puts this marker into OriginalName and the wanted name into NewName.
    private static readonly string ExactNameMarker = new HarmonyArgument(string.Empty, ArgumentMode.Original).OriginalName;

    internal static List<InjectedParam> Resolve(MethodInfo method)
    {
        List<HarmonyArgument> baseArgs = method.GetCustomAttributes(false).OfType<HarmonyArgument>().ToList();
        if (method.DeclaringType != null)
            baseArgs.AddRange(method.DeclaringType.GetCustomAttributes(false).OfType<HarmonyArgument>());

        List<InjectedParam> result = [];
        foreach (ParameterInfo p in method.GetParameters())
        {
            string name = p.Name ?? string.Empty;
            HarmonyArgument? own = p.GetCustomAttributes(false).OfType<HarmonyArgument>().FirstOrDefault();

            if (own != null && own.OriginalName == ExactNameMarker)
            {
                result.Add(new InjectedParam(p, own.NewName, InjectionType.Unknown, isExactName: true));
                continue;
            }

            string realName = own != null
                ? own.OriginalName ?? name
                : RealNameFromBase(baseArgs, name) ?? name;

            result.Add(new InjectedParam(p, realName, Classify(realName)));
        }
        return result;
    }

    private static string? RealNameFromBase(List<HarmonyArgument> baseArgs, string name)
    {
        HarmonyArgument? match = baseArgs.FirstOrDefault(a => a.NewName == name);
        return match != null && !string.IsNullOrEmpty(match.OriginalName) ? match.OriginalName : null;
    }

    private static InjectionType Classify(string realName) => realName switch
    {
        "__instance"       => InjectionType.Instance,
        "__originalMethod" => InjectionType.OriginalMethod,
        "__args"           => InjectionType.ArgsArray,
        "__result"         => InjectionType.Result,
        "__resultRef"      => InjectionType.ResultRef,
        "__state"          => InjectionType.State,
        "__exception"      => InjectionType.Exception,
        "__runOriginal"    => InjectionType.RunOriginal,
        _                  => InjectionType.Unknown
    };
}
