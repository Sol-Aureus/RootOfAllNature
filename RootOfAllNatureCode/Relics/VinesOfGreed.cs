using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;

namespace RootOfAllNature.RootOfAllNatureCode.Relics;

public class VinesOfGreed() : RootOfAllNatureRelic
{
    // Where the relic can show up (only as starter)
    public override RelicRarity Rarity => RelicRarity.Starter;

    // Defining variables to use later
    private Decimal _pendingBonusGold;
    private bool _allowedBonusGold;


    // Setting the gold increase amount
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("GoldScaling", 150m), new DynamicVar("GoldPerTurn", 12m)];

    // Anti-recursion (checking is the gold bonus was already applied)
    public override bool ShouldGainGold(Decimal amount, Player player)
    {
        if (!this._allowedBonusGold || player != this.Owner)
            return true;
        this._pendingBonusGold = Math.Floor(amount * (this.DynamicVars["GoldScaling"].BaseValue / 100m)); // Gets the gold to be gained
        return true;
    }

    // Giving the extra gold
    public override async Task AfterGoldGained(Player player)
    {
        VinesOfGreed gildedVine = this;
        if (player != gildedVine.Owner || !gildedVine._allowedBonusGold || gildedVine._pendingBonusGold <= 0m)
            return;
        Decimal vinePendingBonusGold = gildedVine._pendingBonusGold;
        gildedVine._pendingBonusGold = 0M;
        gildedVine._allowedBonusGold = false;
        gildedVine.Flash(); // Visual effect on the relic
        await PlayerCmd.GainGold(vinePendingBonusGold, gildedVine.Owner); // Give the player gold
    }

    // Allowing gold to be gained after a combat victory
    public override async Task AfterCombatVictory(CombatRoom room)
    {
        VinesOfGreed gildedVine = this;
        gildedVine._allowedBonusGold = true;
    }
    
    public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
    {
        VinesOfGreed greedyVine = this;
        if (side != CombatSide.Player)
            return;
        Decimal greedyVineTurn = this.DynamicVars["GoldPerTurn"].BaseValue;
        await PlayerCmd.GainGold(greedyVineTurn, greedyVine.Owner); // Give the player gold
    }
}