using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using RootOfAllNature.RootOfAllNatureCode.Cards.Abstracts;
using RootOfAllNature.RootOfAllNatureCode.Character;
using RootOfAllNature.RootOfAllNatureCode.Powers;

namespace RootOfAllNature.RootOfAllNatureCode.Cards.Common;

[Pool(typeof(RootOfAllNatureCardPool))]
public class JunglesBounty() : RootOfAllNatureCard(2, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("CashToGive",12), new DynamicVar("BountyToGive",6)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        JunglesBounty junglesBounty = this;
        await CreatureCmd.TriggerAnim(junglesBounty.Owner.Creature, "Cast", junglesBounty.Owner.Character.CastAnimDelay);
        
        await PlayerCmd.GainGold(junglesBounty.DynamicVars["CashToGive"].BaseValue, junglesBounty.Owner);
        await PowerCmd.Apply<BountifulPower>(junglesBounty.Owner.Creature, junglesBounty.DynamicVars["BountyToGive"].BaseValue, junglesBounty.Owner.Creature, junglesBounty);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CashToGive"].UpgradeValueBy(6m);
        DynamicVars["BountyToGive"].UpgradeValueBy(2m);
    }
}