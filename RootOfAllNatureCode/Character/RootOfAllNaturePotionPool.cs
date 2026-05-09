using BaseLib.Abstracts;
using RootOfAllNature.RootOfAllNatureCode.Extensions;
using Godot;

namespace RootOfAllNature.RootOfAllNatureCode.Character;

public class RootOfAllNaturePotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => RootOfAllNature.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}