using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using RootOfAllNature.RootOfAllNatureCode.Cards.Abstracts;
using RootOfAllNature.RootOfAllNatureCode.Character;
using RootOfAllNature.RootOfAllNatureCode.Powers;

namespace RootOfAllNature.RootOfAllNatureCode.Cards.Rare;

[Pool(typeof(RootOfAllNatureCardPool))]
public class RootOfEvil() : RootOfAllNatureCard(0, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [RootOfAllNatureHoverTips.Greed];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("RootedAmount", 50m), new DynamicVar("GoldCost", 20m)];
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        RootOfEvil rootOfEvil = this;
        await CreatureCmd.TriggerAnim(rootOfEvil.Owner.Creature, "Cast", rootOfEvil.Owner.Character.CastAnimDelay);
        
        await PowerCmd.Apply<RootedPower>(rootOfEvil.Owner.Creature, rootOfEvil.DynamicVars["RootedAmount"].BaseValue, rootOfEvil.Owner.Creature, rootOfEvil);
        await PlayerCmd.LoseGold(rootOfEvil.DynamicVars["GoldCost"].BaseValue, Owner);
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars["GoldCost"].UpgradeValueBy(-10m);
    }
}