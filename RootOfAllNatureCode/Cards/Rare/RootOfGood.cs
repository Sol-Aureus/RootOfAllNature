using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using RootOfAllNature.RootOfAllNatureCode.Cards.Abstracts;
using RootOfAllNature.RootOfAllNatureCode.Character;
using RootOfAllNature.RootOfAllNatureCode.Powers;

namespace RootOfAllNature.RootOfAllNatureCode.Cards.Rare;

[Pool(typeof(RootOfAllNatureCardPool))]
public class RootOfGood() : RootOfAllNatureCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("SproutingAmount", 25m)];
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        RootOfGood rootOfGood = this;
        await CreatureCmd.TriggerAnim(rootOfGood.Owner.Creature, "Cast", rootOfGood.Owner.Character.CastAnimDelay);
        
        await PowerCmd.Apply<SproutingPower>(rootOfGood.Owner.Creature, rootOfGood.DynamicVars["SproutingAmount"].BaseValue, rootOfGood.Owner.Creature, rootOfGood);
    }
    
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}