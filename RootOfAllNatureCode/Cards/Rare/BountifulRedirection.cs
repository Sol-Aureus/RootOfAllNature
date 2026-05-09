using BaseLib.Cards.Variables;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using RootOfAllNature.RootOfAllNatureCode.Cards.Abstracts;
using RootOfAllNature.RootOfAllNatureCode.Character;
using RootOfAllNature.RootOfAllNatureCode.Powers;

namespace RootOfAllNature.RootOfAllNatureCode.Cards.Rare;

[Pool(typeof(RootOfAllNatureCardPool))]
public class BountifulRedirection() : RootOfAllNatureGoldCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override Decimal BaseGoldCost => 15m;
    protected override Decimal GoldInterval => 5m;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [RootOfAllNatureHoverTips.Greed];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(4m),
        new CalculationExtraVar(2m),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier(GoldScaling),
        new DynamicVar("GoldInterval", GoldInterval),
        new DynamicVar("GoldCostBase", BaseGoldCost),
        new DynamicVar("GoldCostExtra", 1m),
        new CustomCalculatedVar("GoldCost").WithMultiplier(DisplayGoldCalc),
        new DynamicVar("HarvestAmount", 2m)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        BountifulRedirection bountifulRedirection = this;
        await SpendGoldCost();

        Decimal totalBlock = ((CalculatedBlockVar)DynamicVars["CalculatedBlock"]).Calculate(null);
        await CreatureCmd.GainBlock(bountifulRedirection.Owner.Creature, totalBlock, ValueProp.Move, cardPlay);
        
        await PowerCmd.Apply<HarvestPower>(bountifulRedirection.Owner.Creature, bountifulRedirection.DynamicVars["HarvestAmount"].BaseValue, bountifulRedirection.Owner.Creature, bountifulRedirection);

        ResetGoldSpent();
    }

    protected override void OnUpgrade()
    {
        DynamicVars["HarvestAmount"].UpgradeValueBy(1m);
    }
}