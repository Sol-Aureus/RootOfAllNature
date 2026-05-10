using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using RootOfAllNature.RootOfAllNatureCode.Cards.Common;

namespace RootOfAllNature.RootOfAllNatureCode.Powers;

public class ThornyRoseTempPower : TemporaryThornsPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ThornsPower>(), HoverTipFactory.FromCard<ThornyRose>()];
    public override AbstractModel OriginModel => ModelDb.Card<ThornyRose>();
}