using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using RootOfAllNature.RootOfAllNatureCode.Character;
using RootOfAllNature.RootOfAllNatureCode.Extensions;
using Godot;

namespace RootOfAllNature.RootOfAllNatureCode.Relics;

[Pool(typeof(RootOfAllNatureRelicPool))]
public abstract class RootOfAllNatureRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}