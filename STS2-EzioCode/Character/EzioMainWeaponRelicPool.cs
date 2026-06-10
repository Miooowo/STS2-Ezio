using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

/// <summary>艾吉奥主武器遗物池（开局随机其一；不加入通用遗物商店池）。</summary>
public sealed class EzioMainWeaponRelicPool : TypeListRelicPoolModel
{
    public override string? TextEnergyIconPath => "res://STS2-Ezio/images/energy_ezio.png";

    public override string? BigEnergyIconPath => "res://STS2-Ezio/images/energy_ezio_big.png";

    public override string EnergyColorName => "ezio";
}
