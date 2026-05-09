using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using RootOfAllNature.RootOfAllNatureCode.Relics;

namespace RootOfAllNature.RootOfAllNatureCode.Relics;

public class VinesOfGreed() : RootOfAllNatureRelic
{
    // Where the relic can show up (only as starter)
    public override RelicRarity Rarity => RelicRarity.Starter;

    // Defining variables to use later
    private const string GreedyVineKey = "GreedyVine";
    private Decimal _pendingBonusGold;
    private bool _allowedBonusGold;

    // Assigning the pending bonus gold
    private Decimal PendingBonusGold
    {
        get => this._pendingBonusGold;
        set { this.AssertMutable(); this._pendingBonusGold = value; }
    }

    // Assigning the applied boolean
    private bool AllowedBonusGold
    {
        get => this._allowedBonusGold;
        set { this.AssertMutable(); this._allowedBonusGold = value; }
    }


    // Setting the gold increase amount
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("greedyVineCombat", 2.6m), new DynamicVar("greedyVineTurn", 5m)];

    // Anti-recursion (checking is the gold bonus was already applied)
    public override bool ShouldGainGold(Decimal amount, Player player)
    {
        if (!this.AllowedBonusGold || player != this.Owner)
            return true;
        this.PendingBonusGold = Math.Floor(amount * (this.DynamicVars["greedyVineCombat"].BaseValue - 1m)); // Gets the gold to be gained, multiplies it by the bonus - 1 (so from 2.6 to 1.6)
        return true;
    }

    // Giving the extra gold
    public override async Task AfterGoldGained(Player player)
    {
        VinesOfGreed greedyVine = this;
        if (player != greedyVine.Owner || !greedyVine.AllowedBonusGold || greedyVine.PendingBonusGold <= 0m)
            return;
        Decimal vinePendingBonusGold = greedyVine.PendingBonusGold;
        greedyVine.PendingBonusGold = 0M;
        greedyVine.AllowedBonusGold = false;
        greedyVine.Flash(); // Visual effect on the relic
        await PlayerCmd.GainGold(vinePendingBonusGold, greedyVine.Owner); // Give the player gold
    }

    // Allowing gold to be gained after a combat victory
    public override async Task AfterCombatVictory(CombatRoom room)
    {
        VinesOfGreed greedyVine = this;
        greedyVine.AllowedBonusGold = true;
    }
    
    public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
    {
        VinesOfGreed greedyVine = this;
        if (side != CombatSide.Player)
            return;
        Decimal greedyVineTurn = this.DynamicVars["greedyVineTurn"].BaseValue;
        await PlayerCmd.GainGold(greedyVineTurn, greedyVine.Owner); // Give the player gold
    }
}