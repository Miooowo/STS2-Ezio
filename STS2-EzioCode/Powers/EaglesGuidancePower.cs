using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>鹰的指引：释放「信仰烙下之时」时可按层数换取额外同心轮次（由流程扣层）。</summary>
[RegisterPower]
public sealed class EaglesGuidancePower : ModPowerTemplate
{
    public const int MaxStacks = 6;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: "res://icon.svg",
        BigIconPath: "res://icon.svg");
}
