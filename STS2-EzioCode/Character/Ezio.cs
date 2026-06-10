using System;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Characters;
using STS2RitsuLib.Scaffolding.Godot;

namespace STS2Ezio.Scripts;

[RegisterCharacter]
public class EzioCharacter : ModCharacterTemplate<EzioCardPool, EzioRelicPool, EzioPotionPool>
{
    /// <summary>角色选择锁定说明中的 {Prerequisite}，须与 modmain 里 UnlockEpochAfterRunAs 的前置角色类型一致。</summary>
    protected override Type? UnlocksAfterRunAsType => EzioVanillaUnlock.DefectCharacterType;

    // 角色名称颜色
    public override Color NameColor => new(0.5f, 0.5f, 1f);
    // 能量图标轮廓颜色
    public override Color EnergyLabelOutlineColor => new(0.5f, 0.5f, 1f);
    // 地图绘制颜色
    public override Color MapDrawingColor => new(0.5f, 0.5f, 1f);

    // 人物性别（男女中立）
    public override CharacterGender Gender => CharacterGender.Masculine;

    // 初始血量和金币
    public override int StartingHp => 80;
    public override int StartingGold => 99;

    public override CharacterAssetProfile AssetProfile => CharacterAssetProfiles.Merge(
        CharacterAssetProfiles.Ironclad(),
        new(
            Spine: new(
            // 须与人物场景里 SpineSprite 引用的 SkeletonData 一致（见 scenes/ezio_character.tscn）。
            CombatSkeletonDataPath: "res://spine/new_spine_skeleton_data_resource.tres"),
            Scenes: new(
                // 与工程根目录下 scenes/ 一致（导出后 res://scenes/...）。
                VisualsPath: "res://scenes/ezio_character.tscn",
                EnergyCounterPath: "res://scenes/ezio_energy_counter.tscn",
                MerchantAnimPath: "res://scenes/ezio_character_merchant.tscn",
                RestSiteAnimPath: "res://scenes/ezio_character_rest_site.tscn"
            ),
            Ui: new(
                // 人物头像路径。
                IconTexturePath: "res://icon.svg",
                // 人物头像2号。
                // IconPath: "res://scenes/ui/character_icons/ironclad_icon.tscn",
                // 人物选择背景（须与游戏约定的 char_select_bg_{model_slug}.tscn 一致，见 scenes/screens/char_select/）。
                CharacterSelectBgPath: "res://scenes/screens/char_select/char_select_bg_sts2_ezio_character_ezio_character.tscn",
                // // 人物选择图标。
                CharacterSelectIconPath: "res://STS2-Ezio/images/char_select_ezio.png",
                // 人物选择图标-锁定状态。
                CharacterSelectLockedIconPath: "res://STS2-Ezio/images/char_select_ezio_locked.png"
                // 人物选择过渡动画。
                // CharacterSelectTransitionPath: "res://materials/transitions/ironclad_transition_mat.tres",
                // 地图上的角色标记图标、表情轮盘上的角色头像
                // MapMarkerPath: null
            ),
            Vfx: new(
                // 卡牌拖尾场景。
                // TrailPath: "res://scenes/vfx/card_trail_ironclad.tscn"
            ),
            Audio: new(
                // 攻击音效
                // AttackSfx: null,
                // 施法音效
                // CastSfx: null,
                // 死亡音效
                // DeathSfx: null,
                // 角色选择音效
                // CharacterSelectSfx: null,
                // 过渡音效
                // CharacterTransitionSfx: "event:/sfx/ui/wipe_ironclad"
            ),
            Multiplayer: new(
                // 多人模式-手指。
                // ArmPointingTexturePath: null,
                // 多人模式剪刀石头布-石头。
                // ArmRockTexturePath: null,
                // 多人模式剪刀石头布-布。
                // ArmPaperTexturePath: null,
                // 多人模式剪刀石头布-剪刀。
                // ArmScissorsTexturePath: null
            )));

    // 攻击和施法动画延迟，以对齐动画
    public override float AttackAnimDelay => 0f;
    public override float CastAnimDelay => 0f;

    // 如果你的人物不需要时间线小故事，加上这句。
    public override bool RequiresEpochAndTimeline => false;

    // 自动转换人物场景，让你不需要手动挂脚本。复制即可。
    protected override NCreatureVisuals? TryCreateCreatureVisuals() =>
        // 使用基类工厂类型，避免 Ritsu 工厂表中找不到自定义泛型类型。
        RitsuGodotNodeFactories.CreateFromScenePath<NCreatureVisuals>(AssetProfile.Scenes!.VisualsPath!);

    // 初始卡组：在起始牌类上使用 [RegisterCharacterStarterCard(typeof(EzioCharacter), 数量)]（见 Acting_in_the_Dark.cs）

    // 初始遗物，或者在遗物类上用RegisterCharacterStarterRelic就不用写这个
    // protected override IEnumerable<Type> StartingRelicTypes => [
    //     typeof(Akabeko)
    // ];

    // 攻击建筑师的攻击特效列表
    public override List<string> GetArchitectAttackVfx() => [
        "vfx/vfx_attack_blunt",
        "vfx/vfx_heavy_blunt",
        "vfx/vfx_attack_slash",
        "vfx/vfx_bloody_impact",
        "vfx/vfx_rock_shatter"
    ];
}