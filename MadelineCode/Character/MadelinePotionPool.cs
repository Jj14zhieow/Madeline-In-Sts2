using BaseLib.Abstracts;
using Madeline.MadelineCode.Extensions;
using Godot;

namespace Madeline.MadelineCode.Character;

public class MadelinePotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Madeline.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}