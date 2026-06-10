using STS2Ezio.Scripts;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

[RegisterOwnedCardKeyword(nameof(assassination), IconPath = "res://icon.svg", CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.AfterCardDescription)]
[RegisterOwnedCardKeyword(nameof(pursuit), IconPath = "res://icon.svg", CardDescriptionPlacement = ModKeywordCardDescriptionPlacement.AfterCardDescription)]
public class EzioKeyWord
{
    public static readonly string assassination = ModContentRegistry.GetQualifiedKeywordId(Entry.ModId, nameof(assassination));
    public static readonly string pursuit = ModContentRegistry.GetQualifiedKeywordId(Entry.ModId, nameof(pursuit));
}