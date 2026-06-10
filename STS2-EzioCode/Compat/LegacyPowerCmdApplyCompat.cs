#if STS2_AT_LEAST_0_104_0
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace STS2Ezio.Scripts;

/// <summary>
/// STS2 0.104+ 移除了无 <see cref="PlayerChoiceContext"/> 的 <see cref="PowerCmd.Apply"/> 重载。
/// 对仍按旧 API 编译的其它 mod，在程序集加载后把 IL 中的旧调用改写为新签名。
/// </summary>
internal static class LegacyPowerCmdApplyCompat
{
    private static readonly HashSet<string> PatchedMethodIds = new();
    private static MethodInfo? _newApply;
    private static MethodInfo? _newApplyMany;
    private static ConstructorInfo? _throwingContextCtor;

    public static void Install(Harmony harmony)
    {
        _newApply = AccessTools.Method(
            typeof(PowerCmd),
            nameof(PowerCmd.Apply),
            [typeof(PlayerChoiceContext), typeof(Creature), typeof(decimal), typeof(Creature), typeof(CardModel), typeof(bool)]);
        _newApplyMany = AccessTools.Method(
            typeof(PowerCmd),
            nameof(PowerCmd.Apply),
            [
                typeof(PlayerChoiceContext), typeof(IEnumerable<Creature>), typeof(decimal),
                typeof(Creature), typeof(CardModel), typeof(bool),
            ]);
        _throwingContextCtor = AccessTools.Constructor(typeof(ThrowingPlayerChoiceContext), []);

        if (_newApply == null)
        {
            Entry.Logger.Warn("[LegacyPowerCmdApplyCompat] New PowerCmd.Apply overload not found; skip compat.");
            return;
        }

        AppDomain.CurrentDomain.AssemblyLoad += (_, args) => TryPatchAssembly(harmony, args.LoadedAssembly);
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            TryPatchAssembly(harmony, asm);
    }

    private static void TryPatchAssembly(Harmony harmony, Assembly assembly)
    {
        var name = assembly.GetName().Name ?? string.Empty;
        if (ShouldSkipAssembly(name))
            return;

        Type[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            types = ex.Types.Where(t => t != null).Cast<Type>().ToArray();
        }

        foreach (var type in types)
        {
            MethodInfo[] methods;
            try
            {
                methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public |
                                          BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            }
            catch
            {
                continue;
            }

            foreach (var method in methods)
            {
                if (!method.HasMethodBody() || method.IsAbstract)
                    continue;
                if (!ReferencesLegacyPowerCmdApply(method))
                    continue;

                var id = method.MetadataToken + "|" + assembly.FullName;
                if (!PatchedMethodIds.Add(id))
                    continue;

                try
                {
                    harmony.Patch(
                        method,
                        transpiler: new HarmonyMethod(typeof(LegacyPowerCmdApplyCompat), nameof(Transpiler)));
                }
                catch (Exception ex)
                {
                    Entry.Logger.Warn(
                        $"[LegacyPowerCmdApplyCompat] Failed to patch {type.FullName}.{method.Name}: {ex.Message}");
                }
            }
        }
    }

    private static bool ShouldSkipAssembly(string name) =>
        name is "sts2" or "STS2-Ezio" or "STS2-RitsuLib" or "0Harmony"
        || name.StartsWith("System.", StringComparison.Ordinal)
        || name.StartsWith("Godot", StringComparison.Ordinal)
        || name.StartsWith("Microsoft.", StringComparison.Ordinal)
        || name.StartsWith("netstandard", StringComparison.Ordinal);

    private static bool ReferencesLegacyPowerCmdApply(MethodBase method)
    {
        try
        {
            var body = method.GetMethodBody();
            if (body == null)
                return false;

            var il = body.GetILAsByteArray();
            if (il == null || il.Length == 0)
                return false;

            foreach (var ins in PatchProcessor.GetCurrentInstructions(method))
            {
                if (ins.opcode != OpCodes.Call && ins.opcode != OpCodes.Callvirt)
                    continue;
                if (ins.operand is MethodInfo mi && IsLegacyPowerCmdApply(mi))
                    return true;
            }
        }
        catch
        {
            return false;
        }

        return false;
    }

    private static bool IsLegacyPowerCmdApply(MethodInfo method)
    {
        if (method.DeclaringType != typeof(PowerCmd) || method.Name != nameof(PowerCmd.Apply))
            return false;

        var parameters = method.GetParameters();
        if (parameters.Length == 0)
            return false;
        return parameters[0].ParameterType == typeof(Creature)
               || parameters[0].ParameterType == typeof(IEnumerable<Creature>);
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        if (_newApply == null || _throwingContextCtor == null)
            return instructions;

        var rewritten = new List<CodeInstruction>();
        var changed = false;

        foreach (var ins in instructions)
        {
            if ((ins.opcode == OpCodes.Call || ins.opcode == OpCodes.Callvirt)
                && ins.operand is MethodInfo legacy && IsLegacyPowerCmdApply(legacy))
            {
                rewritten.Add(new CodeInstruction(OpCodes.Newobj, _throwingContextCtor));

                if (legacy.GetParameters()[0].ParameterType == typeof(IEnumerable<Creature>))
                {
                    if (_newApplyMany != null)
                    {
                        var genericMany = _newApplyMany.MakeGenericMethod(legacy.GetGenericArguments());
                        rewritten.Add(new CodeInstruction(OpCodes.Call, genericMany));
                    }
                    else
                        rewritten.Add(ins);
                }
                else
                {
                    var genericSingle = _newApply.MakeGenericMethod(legacy.GetGenericArguments());
                    rewritten.Add(new CodeInstruction(OpCodes.Call, genericSingle));
                }

                changed = true;
                continue;
            }

            rewritten.Add(ins);
        }

        return changed ? rewritten : instructions;
    }
}
#endif
