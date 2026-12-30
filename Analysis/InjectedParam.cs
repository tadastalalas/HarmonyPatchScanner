using System;
using System.Reflection;

namespace HarmonyPatchScanner.Analysis;

internal sealed class InjectedParam
{
    internal ParameterInfo Parameter { get; }
    /// <summary>Name after [HarmonyArgument] renames are undone — what Harmony matches against.</summary>
    internal string RealName { get; }
    internal InjectionType Type { get; }

    internal InjectedParam(ParameterInfo parameter, string realName, InjectionType type)
    {
        Parameter = parameter;
        RealName  = realName;
        Type      = type;
    }

    internal bool IsByRef  => Parameter.ParameterType.IsByRef || Parameter.IsOut;
    internal bool IsField  => Type == InjectionType.Unknown && RealName.StartsWith("___", StringComparison.Ordinal);
    internal string FieldName => RealName.Substring(3);

    /// <summary>"__0", "__1" — argument by zero-based index.</summary>
    internal bool TryGetArgIndex(out int index)
    {
        index = -1;
        return Type == InjectionType.Unknown
            && !IsField
            && RealName.StartsWith("__", StringComparison.Ordinal)
            && int.TryParse(RealName.Substring(2), out index);
    }
}
