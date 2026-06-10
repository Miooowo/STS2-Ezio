using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Timeline;
using STS2RitsuLib;
using STS2RitsuLib.Interop;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2Ezio.Scripts;

[ModInitializer(nameof(Init))]
public class Entry
{
	// 须与 STS2-Ezio.json 的 id 一致，否则本地化合并与 ModelId 会对不上清单。
	public const string ModId = "STS2-Ezio";
	public static readonly Logger Logger = RitsuLibFramework.CreateLogger(ModId);

	public static void Init()
	{
		var harmony = new Harmony(ModId);
		harmony.PatchAll(Assembly.GetExecutingAssembly());
#if STS2_AT_LEAST_0_104_0
		LegacyPowerCmdApplyCompat.Install(harmony);
#endif

		var assembly = Assembly.GetExecutingAssembly();
		RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, Logger);
		// 自动注册内容
		ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);

		// Ezio 默认锁定；用故障机器人完成任意一局后授予解锁 epoch（RequireEpoch 将角色与该 epoch 绑定）。
		RitsuLibFramework.CreateContentPack(ModId)
			.Epoch<EzioCharacterUnlockEpoch>()
			.ModEpochAutoTimelineSlotInColumn<EzioCharacterUnlockEpoch>(EpochEra.Seeds0)
			.RequireEpoch<EzioCharacter, EzioCharacterUnlockEpoch>()
			// Ritsu 的 SharedRelicPool<T> 只把池挂进 ModelDb.AllRelicPools（图鉴 / UnlockState.Relics 汇总用），
			// 与原版类 SharedRelicPool 无关。RelicGrabBag 仅从 SharedRelicPool + 当前角色 RelicPool 取货，
			// 故主副武器遗物不会进共享掉落袋，其他角色也抽不到（仍只靠开局 Harmony 发给艾吉奥）。
			.SharedRelicPool<EzioMainWeaponRelicPool>()
			.SharedRelicPool<EzioOffWeaponRelicPool>()
			// 与角色同一 epoch：时间线解锁艾吉奥后图鉴可见。
			.RequireEpoch<VenetianFalchion, EzioCharacterUnlockEpoch>()
			.RequireEpoch<CaptainSword, EzioCharacterUnlockEpoch>()
			.RequireEpoch<CondottieroWarhammer, EzioCharacterUnlockEpoch>()
			.RequireEpoch<ChanneledCinquedea, EzioCharacterUnlockEpoch>()
			.RequireEpoch<ButcherKnife, EzioCharacterUnlockEpoch>()
			.Custom(ctx =>
			{
				var defect = EzioVanillaUnlock.DefectCharacterType;
				if (defect == null)
				{
					Logger.Error("Could not resolve vanilla Defect character type; Ezio unlock after Defect run was not registered.");
					return;
				}

				ctx.Unlocks.UnlockEpochAfterRunAs(defect, typeof(EzioCharacterUnlockEpoch));
			})
			.Apply();
	}
}
