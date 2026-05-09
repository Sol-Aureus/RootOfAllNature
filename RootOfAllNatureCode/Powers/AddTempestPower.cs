using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using RootOfAllNature.RootOfAllNatureCode.Cards.Basic;

namespace RootOfAllNature.RootOfAllNatureCode.Powers;

public class AddTempestPower() : RootOfAllNaturePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<CalmingNature>()];

    // Add Calming Nature to the player's hand at the start of their next turn
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        AddTempestPower addTempestPower = this;
        CalmingNature? secondaryCard = addTempestPower.Owner.CombatState?.CreateCard<CalmingNature>(player);
        if (secondaryCard != null)
        {
            if (addTempestPower.Amount == 2)
                CardCmd.Upgrade(secondaryCard);
            await CardPileCmd.AddGeneratedCardToCombat(secondaryCard, PileType.Hand, true);
        }
        addTempestPower.Flash();
        await PowerCmd.Remove(addTempestPower);
    }
}