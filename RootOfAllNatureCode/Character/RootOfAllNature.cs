using BaseLib.Abstracts;
using RootOfAllNature.RootOfAllNatureCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using RootOfAllNature.RootOfAllNatureCode.Cards.Basic;
using RootOfAllNature.RootOfAllNatureCode.Cards.Common;
using RootOfAllNature.RootOfAllNatureCode.Relics;

namespace RootOfAllNature.RootOfAllNatureCode.Character;

public class RootOfAllNature : PlaceholderCharacterModel
{
    public const string CharacterId = "RootOfAllNature";

    public static readonly Color Color = new("ffffff");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 72;
    public override int StartingGold => 22;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeRootOfAllNature>(),
        ModelDb.Card<StrikeRootOfAllNature>(),
        ModelDb.Card<StrikeRootOfAllNature>(),
        ModelDb.Card<StrikeRootOfAllNature>(),
        ModelDb.Card<DefendRootOfAllNature>(),
        ModelDb.Card<DefendRootOfAllNature>(),
        ModelDb.Card<DefendRootOfAllNature>(),
        ModelDb.Card<DefendRootOfAllNature>(),
        ModelDb.Card<DruidVines>(),
        ModelDb.Card<CalmingNature>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<GildedVine>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<RootOfAllNatureCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<RootOfAllNatureRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<RootOfAllNaturePotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images.
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    } */
    

    public override string CustomIconTexturePath => "character_icon_rootofallnature.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_rootofallnature.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_rootofallnature_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_rootofallnature.png".CharacterUiPath();
}