using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using RootOfAllNature.RootOfAllNatureCode.Cards.Basic;

namespace RootOfAllNature.RootOfAllNatureCode.Powers;

public class AddSerenePower() : RootOfAllNaturePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<PrimordialStorm>()];

    // Add Primordial Storm to the player's hand at the start of their next turn
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        AddSerenePower addSerenePower = this;
        PrimordialStorm? secondaryCard = addSerenePower.Owner.CombatState?.CreateCard<PrimordialStorm>(player);
        if (secondaryCard != null)
        {
            if (addSerenePower.Amount == 2)
                CardCmd.Upgrade(secondaryCard);
            await CardPileCmd.AddGeneratedCardToCombat(secondaryCard, PileType.Hand, true);
        }
        addSerenePower.Flash();
        await PowerCmd.Remove(addSerenePower);
    }
}