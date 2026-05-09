using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using RootOfAllNature.RootOfAllNatureCode.Cards.Basic;

namespace RootOfAllNature.RootOfAllNatureCode.Powers;

public class BountifulPower() : RootOfAllNaturePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    // At the start of the player's turn, gain X gold
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        BountifulPower bountifulPower = this;
        bountifulPower.Flash();
        await PlayerCmd.GainGold(bountifulPower.Amount, player);
        await PowerCmd.Decrement(bountifulPower);
    }
}