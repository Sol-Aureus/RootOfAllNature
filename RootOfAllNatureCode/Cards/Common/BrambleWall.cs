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

namespace RootOfAllNature.RootOfAllNatureCode.Cards.Common;

[Pool(typeof(RootOfAllNatureCardPool))]
public class BrambleWall() : RootOfAllNatureGoldCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override Decimal BaseGoldCost => 5m;
    protected override Decimal GoldInterval => 5m;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [RootOfAllNatureHoverTips.Greed];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(3m),
        new CalculationExtraVar(2m),
        new CalculatedBlockVar(ValueProp.Move).WithMultiplier(GoldScaling),
        new DynamicVar("GoldInterval", GoldInterval),
        new DynamicVar("GoldCostBase", BaseGoldCost),
        new DynamicVar("GoldCostExtra", 1m),
        new CustomCalculatedVar("GoldCost").WithMultiplier(DisplayGoldCalc)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        BrambleWall brambleWall = this;
        await SpendGoldCost();

        Decimal totalBlock = ((CalculatedBlockVar)DynamicVars["CalculatedBlock"]).Calculate(null);
        await CreatureCmd.GainBlock(brambleWall.Owner.Creature, totalBlock, ValueProp.Move, cardPlay);

        ResetGoldSpent();
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
        DynamicVars.CalculationExtra.UpgradeValueBy(1m);
    }
}