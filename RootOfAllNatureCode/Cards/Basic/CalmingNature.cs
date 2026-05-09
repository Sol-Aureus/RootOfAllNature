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
public class CalmingNature() : RootOfAllNatureCard(0, CardType.Power, CardRarity.Basic, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Innate, CardKeyword.Retain, CardKeyword.Eternal,  CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("SereneAmount", 12m), new DynamicVar("AddSereneAmount", 1m)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<PrimordialStorm>(IsUpgraded), HoverTipFactory.FromPower<SerenePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        CalmingNature primaryCard = this;
        await CreatureCmd.TriggerAnim(primaryCard.Owner.Creature, "Cast", primaryCard.Owner.Character.CastAnimDelay);
        
        await PowerCmd.Apply<AddSerenePower>(primaryCard.Owner.Creature, primaryCard.DynamicVars["AddSereneAmount"].BaseValue, primaryCard.Owner.Creature, primaryCard);
        await PowerCmd.Apply<SerenePower>(primaryCard.Owner.Creature, primaryCard.DynamicVars["SereneAmount"].BaseValue, primaryCard.Owner.Creature, primaryCard);
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars["SereneAmount"].UpgradeValueBy(6m);
        DynamicVars["AddSereneAmount"].UpgradeValueBy(1m);
    }
}