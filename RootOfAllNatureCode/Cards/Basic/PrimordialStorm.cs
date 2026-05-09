using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using RootOfAllNature.RootOfAllNatureCode.Cards.Abstracts;
using RootOfAllNature.RootOfAllNatureCode.Character;
using RootOfAllNature.RootOfAllNatureCode.Powers;

namespace RootOfAllNature.RootOfAllNatureCode.Cards.Basic;

[Pool(typeof(RootOfAllNatureCardPool))]
public class PrimordialStorm() : RootOfAllNatureCard(0, CardType.Power, CardRarity.Basic, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Innate, CardKeyword.Retain, CardKeyword.Eternal,  CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("TempestAmount", 4m), new DynamicVar("AddTempestAmount", 1m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<CalmingNature>(IsUpgraded), HoverTipFactory.FromPower<TempestPower>(), RootOfAllNatureHoverTips.Greed];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        PrimordialStorm primaryCard = this;
        await CreatureCmd.TriggerAnim(primaryCard.Owner.Creature, "Cast", primaryCard.Owner.Character.CastAnimDelay);
        
        await PowerCmd.Apply<AddTempestPower>(primaryCard.Owner.Creature, primaryCard.DynamicVars["AddTempestAmount"].BaseValue, primaryCard.Owner.Creature, primaryCard);
        await PowerCmd.Apply<TempestPower>(primaryCard.Owner.Creature, primaryCard.DynamicVars["TempestAmount"].BaseValue, primaryCard.Owner.Creature, primaryCard);
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars["TempestAmount"].UpgradeValueBy(2m);
        DynamicVars["AddTempestAmount"].UpgradeValueBy(1m);
    }
}