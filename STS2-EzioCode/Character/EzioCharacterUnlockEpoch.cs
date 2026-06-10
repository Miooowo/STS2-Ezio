using MegaCrit.Sts2.Core.Timeline;
using STS2RitsuLib.Timeline.Scaffolding;

namespace STS2Ezio.Scripts;

/// <summary>时间线节点：解锁 Ezio（在打完一局故障机器人后由解锁规则授予该 epoch）。</summary>
public class EzioCharacterUnlockEpoch : CharacterUnlockEpochTemplate<EzioCharacter>
{
    public override string Id => "STS2_EZIO_EPOCH_EZIO_CHARACTER_UNLOCK";

    // 明确覆盖大图路径，避免 EpochModel 默认去读不存在的
    // res://images/timeline/epoch_portraits/{id}.png
    public override string? CustomBigPortraitPath => "res://STS2-Ezio/images/char_select_ezio.png";

    // 避免框架把该 epoch 当成必须提供完整原版时间线美术资源的节点。
    public override bool IsArtPlaceholder => true;
}
