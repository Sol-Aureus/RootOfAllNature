using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace RootOfAllNature.RootOfAllNatureCode;

public static class RootOfAllNatureHoverTips
{
    public static readonly IHoverTip Greed = new HoverTip(
        new LocString("static_hover_tips", "greed.title"),
        new LocString("static_hover_tips", "greed.description")
    );
}