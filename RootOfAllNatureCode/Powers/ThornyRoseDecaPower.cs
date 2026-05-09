using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using RootOfAllNature.RootOfAllNatureCode.Cards.Common;

namespace RootOfAllNature.RootOfAllNatureCode.Powers;

public class ThornyRoseDecaPower : DecayingThornsPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ThornsPower>(), HoverTipFactory.FromCard<BrambleWall>()];
    public override AbstractModel OriginModel => ModelDb.Card<BrambleWall>();
}