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

namespace RootOfAllNature.RootOfAllNatureCode.Cards.Uncommon;

[Pool(typeof(RootOfAllNatureCardPool))]
public class Brambles() : RootOfAllNatureGoldCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override Decimal BaseGoldCost => 10m;
    protected override Decimal GoldInterval => 5m;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [RootOfAllNatureHoverTips.Greed];
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(5m),
        new ExtraDamageVar(3m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(GoldScaling),
        new DynamicVar("GoldInterval", GoldInterval),
        new DynamicVar("GoldCostBase", BaseGoldCost),
        new DynamicVar("GoldCostExtra", 1m),
        new CustomCalculatedVar("GoldCost").WithMultiplier(DisplayGoldCalc)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Brambles brambles = this;
        await SpendGoldCost();

        Decimal totalDamage = ((CalculatedDamageVar)DynamicVars["CalculatedDamage"]).Calculate(cardPlay.Target);
        if (brambles.CombatState != null)
            await DamageCmd.Attack(totalDamage)
                .FromCard(this)
                .TargetingAllOpponents(brambles.CombatState)
                .WithHitFx("vfx/vfx_attack_slash", tmpSfx: "slash_attack.mp3")
                .SpawningHitVfxOnEachCreature()
                .Execute(choiceContext);

        ResetGoldSpent();
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3m);
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
}