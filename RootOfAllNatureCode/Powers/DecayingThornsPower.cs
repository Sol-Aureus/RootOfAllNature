using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace RootOfAllNature.RootOfAllNatureCode.Powers;

public abstract class DecayingThornsPower : RootOfAllNaturePower, ITemporaryPower
{
    private bool _shouldIgnoreNextInstance;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public abstract AbstractModel OriginModel { get; }
    public PowerModel InternallyAppliedPower => ModelDb.Power<ThornsPower>();

    public void IgnoreNextInstance() => _shouldIgnoreNextInstance = true;

    public override async Task BeforeApplied(Creature target, Decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (_shouldIgnoreNextInstance) { _shouldIgnoreNextInstance = false; return; }
        await PowerCmd.Apply<ThornsPower>(target, amount, applier, cardSource, true);
    }

    public override async Task AfterPowerAmountChanged(PowerModel power, Decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (amount == Amount || power != this) return;
        if (_shouldIgnoreNextInstance) { _shouldIgnoreNextInstance = false; return; }
        await PowerCmd.Apply<ThornsPower>(Owner, amount, applier, cardSource, true);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        Flash();
        IgnoreNextInstance();
        await PowerCmd.Apply<ThornsPower>(Owner, Math.Floor(-Amount / 2m), Owner, null);
        await PowerCmd.ModifyAmount(this, Math.Floor(-Amount / 2m), Owner, null);
    }
}