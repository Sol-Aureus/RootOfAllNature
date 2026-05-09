using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace RootOfAllNature.RootOfAllNatureCode.Powers;

public class HarvestPower() : RootOfAllNaturePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        HarvestPower harvestPower = this;
        if (target != harvestPower.Owner || result.BlockedDamage <= 0 || !props.IsPoweredAttack() || dealer == null)
            return;

        Decimal goldToGain = result.BlockedDamage * harvestPower.Amount;

        if (harvestPower.Owner.Player != null)
        {
            harvestPower.Flash();
            await PlayerCmd.GainGold(goldToGain, harvestPower.Owner.Player);
        }
    }
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        HarvestPower harvestPower = this;
        await PowerCmd.Remove(harvestPower);
    }
}