using BaseLib.Abstracts;
using BaseLib.Extensions;
using RootOfAllNature.RootOfAllNatureCode.Extensions;
using Godot;

namespace RootOfAllNature.RootOfAllNatureCode.Powers;

public abstract class RootOfAllNaturePower : CustomPowerModel
{
    //Loads from RootOfAllNature/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}