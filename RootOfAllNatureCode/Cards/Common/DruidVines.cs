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
public class DruidVines() : RootOfAllNatureGoldCard(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override Decimal BaseGoldCost => 5m;
    protected override Decimal GoldInterval => 5m;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [RootOfAllNatureHoverTips.Greed];
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(4m),
        new ExtraDamageVar(2m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(GoldScaling),
        new DynamicVar("GoldInterval", GoldInterval),
        new DynamicVar("GoldCostBase", BaseGoldCost),
        new DynamicVar("GoldCostExtra", 1m),
        new CustomCalculatedVar("GoldCost").WithMultiplier(DisplayGoldCalc)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await SpendGoldCost();

        Decimal totalDamage = ((CalculatedDamageVar)DynamicVars["CalculatedDamage"]).Calculate(cardPlay.Target);
        await DamageCmd.Attack(totalDamage)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash", tmpSfx: "slash_attack.mp3")
            .Execute(choiceContext);

        ResetGoldSpent();
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
}