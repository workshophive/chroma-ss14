using Content.Client.Stylesheets;
using Robust.Client.UserInterface;
using static Content.Client.Stylesheets.StylesheetHelpers;
using Content.Client.Stylesheets.StylesheetDefinitions;
using Robust.Shared.Utility;
using Content.Client.Stylesheets.Fonts;
using Content.Client.Stylesheets.SheetletConfigs;

namespace Content.Client._Offbrand;

[Sheetlet(typeof(CommonStylesheetDefinition))]
public sealed class OffbrandSheetlet<T> : ISheetlet<T>
    where T : ISheetletConfig, IFontConfig
{
    public const string ClassFieldLabel = "field-label";
    public const string ClassFieldValue = "field-value";
    public const string ClassFieldLabelLarge = "field-label-large";
    public const string ClassFieldValueLarge = "field-value-large";
    public const string ClassFieldAir = "field-air";
    public const string ClassFieldBlood = "field-blood";
    public const string ClassFieldHeart = "field-heart";

    public StyleRule[] GetRules(StylesheetDefinition sheet, T config)
    {
        return
        [
            E()
                .Class(ClassFieldLabel)
                .Font(config.BaseFont.GetFont(11)),
            E()
                .Class(ClassFieldLabelLarge)
                .Font(config.BaseFont.GetFont(12)),
            E()
                .Class(ClassFieldValueLarge)
                .Font(config.BaseFont.GetFont(22, FontKind.Bold)),
            E()
                .Class(ClassFieldValue)
                .Font(config.BaseFont.GetFont(16, FontKind.Bold)),
            E()
                .Class(ClassFieldAir)
                .FontColor(Color.FromHex("#44f0d3")),
            E()
                .Class(ClassFieldBlood)
                .FontColor(Color.FromHex("#ff6c7f")),
            E()
                .Class(ClassFieldHeart)
                .FontColor(Color.FromHex("#ff8255")),
        ];
    }
}
