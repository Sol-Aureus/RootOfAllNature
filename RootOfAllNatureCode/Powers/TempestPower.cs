using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace RootOfAllNature.RootOfAllNatureCode.Powers;

public class TempestPower() : RootOfAllNaturePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [RootOfAllNatureHoverTips.Greed, HoverTipFactory.FromPower<SerenePower>()];
    
    // Remove all Serene on application
    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (applier != null) 
            return PowerCmd.Remove<SerenePower>(applier);
        return Task.CompletedTask;
    }
}