using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using RootOfAllNature.RootOfAllNatureCode.Powers;

namespace RootOfAllNature.RootOfAllNatureCode.Cards.Abstracts;

public abstract class RootOfAllNatureGoldCard(int cost, CardType type, CardRarity rarity, TargetType target) : RootOfAllNature.RootOfAllNatureCode.Cards.Abstracts.RootOfAllNatureCard(cost, type, rarity, target)
{
    protected Decimal GoldSpent = 0m;

    // Override these per card
    protected virtual Decimal BaseGoldCost => GoldInterval;
    protected virtual Decimal GoldInterval => 5m;

    // Wrathful bonus gold, snapped to interval boundaries
    private Decimal WrathfulBonus()
    {
        if (!Owner.HasPower<TempestPower>()) return 0m;
        Decimal percent = Owner.Creature.GetPowerAmount<TempestPower>() / 100m;
        return Owner.Gold * percent;
    }
    
    // Rooted bonus gold, snapped to interval boundaries
    private Decimal RootedBonus()
    {
        if (!Owner.HasPower<RootedPower>()) return 1m;
        Decimal percent = Owner.Creature.GetPowerAmount<RootedPower>() / 100m;
        return percent + 1m;
    }

    protected async Task SpendGoldCost()
    {
        GoldSpent = Math.Floor((BaseGoldCost + WrathfulBonus()) * RootedBonus() / GoldInterval) * GoldInterval;
        await PlayerCmd.LoseGold(GoldSpent, Owner);
    }

    protected void ResetGoldSpent() => GoldSpent = 0m;

    // Shared static multipliers - cast to base class instead of specific card
    protected static Decimal GoldScaling(CardModel card, Creature? _)
    {
        var root = (RootOfAllNatureGoldCard)card;
        if (root.GoldSpent > 0m)
        {
            Decimal intervals = Math.Floor(root.GoldSpent / root.GoldInterval);
            if (root.Owner.HasPower<SproutingPower>())
            {
                Decimal bonus = root.Owner.Creature.GetPowerAmount<SproutingPower>() / 100m;
                intervals *= 1m + bonus;
            }
            return Math.Floor(intervals);
        }

        Decimal previewIntervals = root.BaseGoldCost / root.GoldInterval;
        if (root.Owner.HasPower<TempestPower>())
        {
            Decimal percent = root.Owner.Creature.GetPowerAmount<TempestPower>() / 100m;
            previewIntervals += root.Owner.Gold * percent / root.GoldInterval;
        }
        if (root.Owner.HasPower<RootedPower>())
        {
            Decimal percent = root.Owner.Creature.GetPowerAmount<RootedPower>() / 100m;
            previewIntervals *= percent + 1m;
        }

        previewIntervals = Math.Floor(previewIntervals); // Floor BEFORE Sprouting

        if (root.Owner.HasPower<SproutingPower>())
        {
            Decimal bonus = root.Owner.Creature.GetPowerAmount<SproutingPower>() / 100m;
            previewIntervals *= 1m + bonus;
        }
        
        return Math.Floor(previewIntervals);
    }

    protected static Decimal DisplayGoldCalc(CardModel card, Creature? _)
    
    {
        var root = (RootOfAllNatureGoldCard)card;
        if (root.GoldSpent > 0m)
            return root.GoldSpent;

        Decimal goldToUse = root.BaseGoldCost;
        if (root.Owner.HasPower<TempestPower>())
        {
            Decimal percent = root.Owner.Creature.GetPowerAmount<TempestPower>() / 100m;
            goldToUse += root.Owner.Gold * percent;
        }

        if (root.Owner.HasPower<RootedPower>())
        {
            Decimal percent = root.Owner.Creature.GetPowerAmount<RootedPower>() / 100m;
            goldToUse *= percent + 1m;
        }

        goldToUse -= root.BaseGoldCost;
        
        return Math.Floor(goldToUse / root.GoldInterval) * root.GoldInterval;
    }
}