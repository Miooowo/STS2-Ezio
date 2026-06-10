using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

public class EzioRelicPool : TypeListRelicPoolModel
{
    // 描述中使用的能量图标。大小为24x24。
    public override string? TextEnergyIconPath => "res://STS2-Ezio/images/energy_ezio.png";
    // tooltip和卡牌左上角的能量图标。大小为74x74。
    public override string? BigEnergyIconPath => "res://STS2-Ezio/images/energy_ezio_big.png";

    public override string EnergyColorName => "ezio";
}