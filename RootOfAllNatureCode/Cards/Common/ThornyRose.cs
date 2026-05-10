using BaseLib.Cards.Variables;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using RootOfAllNature.RootOfAllNatureCode.Cards.Abstracts;
using RootOfAllNature.RootOfAllNatureCode.Character;
using RootOfAllNature.RootOfAllNatureCode.Powers;

namespace RootOfAllNature.RootOfAllNatureCode.Cards.Common;

[Pool(typeof(RootOfAllNatureCardPool))]
public class ThornyRose() : RootOfAllNatureGoldCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override Decimal BaseGoldCost => 0m;
    protected override Decimal GoldInterval => 10m;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [RootOfAllNatureHoverTips.Greed, HoverTipFactory.FromPower<ThornsPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ThornsAmountBase", 4m),
        new DynamicVar("ThornsAmountExtra", 2m),
        new CustomCalculatedVar("ThornsAmount").WithMultiplier(GoldScaling),
        new DynamicVar("GoldInterval", GoldInterval),
        new DynamicVar("GoldCostBase", BaseGoldCost),
        new DynamicVar("GoldCostExtra", 1m),
        new CustomCalculatedVar("GoldCost").WithMultiplier(DisplayGoldCalc)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ThornyRose brambleWall = this;
        await CreatureCmd.TriggerAnim(brambleWall.Owner.Creature, "Cast", brambleWall.Owner.Character.CastAnimDelay);
        await SpendGoldCost();

        Decimal totalThorns = ((CustomCalculatedVar)DynamicVars["ThornsAmount"]).Calculate(null);
        
        if (brambleWall.Owner.Creature.HasPower<PatiencePower>())
            await PowerCmd.Apply<ThornyRoseDecaPower>(brambleWall.Owner.Creature, totalThorns, brambleWall.Owner.Creature, brambleWall);
        else
            await PowerCmd.Apply<ThornyRoseTempPower>(brambleWall.Owner.Creature, totalThorns, brambleWall.Owner.Creature, brambleWall);

        ResetGoldSpent();
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ThornsAmountBase"].UpgradeValueBy(2m);
        DynamicVars["ThornsAmountExtra"].UpgradeValueBy(1m);
    }
}