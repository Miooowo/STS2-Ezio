using System;

namespace STS2Ezio.Scripts;

/// <summary>解析本体「故障机器人」角色 CLR 类型，供解锁条件与 {Prerequisite} 文案使用（不同版本命名空间可能不同）。</summary>
internal static class EzioVanillaUnlock
{
    private static Type? _defectCharacterType;

    internal static Type? DefectCharacterType => _defectCharacterType ??= ResolveDefectCharacterType();

    private static Type? ResolveDefectCharacterType()
    {
        const string asm = "sts2";
        ReadOnlySpan<string> qualifiedNames =
        [
            $"MegaCrit.Sts2.Core.Entities.Characters.DefectCharacter, {asm}",
            $"MegaCrit.Sts2.Core.Entities.Characters.Defect, {asm}",
            $"MegaCrit.Sts2.Core.Models.Characters.DefectCharacter, {asm}",
        ];
        foreach (var q in qualifiedNames)
        {
            var t = Type.GetType(q, throwOnError: false);
            if (t != null)
                return t;
        }

        foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (!string.Equals(a.GetName().Name, asm, StringComparison.OrdinalIgnoreCase))
                continue;
            Type? match = null;
            try
            {
                foreach (var t in a.GetExportedTypes())
                {
                    if (t.Name is "DefectCharacter" or "Defect")
                    {
                        match = t;
                        break;
                    }
                }
            }
            catch
            {
                // ignore
            }

            if (match != null)
                return match;
        }

        return null;
    }
}
