using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace RootOfAllNature.RootOfAllNatureCode.Powers;

public class SerenePower() : RootOfAllNaturePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<TempestPower>()];
    
    // Remove all Tempest on application
    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        if (applier != null) 
            return PowerCmd.Remove<TempestPower>(applier);
        return Task.CompletedTask;
    }

    // At the start of the player's turn, gain X gold
    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        SerenePower serenePower = this;
        serenePower.Flash();
        return PlayerCmd.GainGold(serenePower.Amount, player);
    }
}