namespace STS2Ezio.Scripts;

/// <summary>
/// 与 <see cref="EzioTipFactory.Static"/> 搭配：键为 <c>StringHelper.Slugify(枚举名).title</c> / <c>.description</c>（表 <c>static_hover_tips</c>）。
/// 成员须用 PascalCase；全大写如 <c>SYNC_RATE</c> 会被 Slugify 拆碎（例如 <c>S_YN_C_R_AT_E</c>）。
/// </summary>
public enum EzioStaticHoverTip
{
    /// <summary>刺客三诫：同步率（JSON：<c>SYNC_RATE.title</c> / <c>SYNC_RATE.description</c>）。</summary>
    SyncRate,
    /// <summary>信仰烙下之时：信仰烙下之时（JSON：<c>BRANDING_OF_FAITH.title</c> / <c>BRANDING_OF_FAITH.description</c>）。</summary>
    BrandingOfFaith,
}
