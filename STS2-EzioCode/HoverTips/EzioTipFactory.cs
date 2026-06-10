using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Helpers;

namespace STS2Ezio.Scripts;

public static class EzioTipFactory
{
	private static LocString L10NStatic(string entry)
	{
		return new LocString("static_hover_tips", entry);
	}
	public static IHoverTip Static(EzioStaticHoverTip tip, params DynamicVar[] vars)
	{
		// PascalCase 枚举名 → Slugify → 与 static_hover_tips 中大写键一致（如 SyncRate → SYNC_RATE）
		string text = StringHelper.Slugify(tip.ToString());
		LocString locString = L10NStatic(text + ".title");
		LocString locString2 = L10NStatic(text + ".description");
		foreach (DynamicVar dynamicVar in vars)
		{
			locString.Add(dynamicVar);
			locString2.Add(dynamicVar);
		}
		return new HoverTip(locString, locString2);
	}
}
