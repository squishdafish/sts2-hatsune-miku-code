using BaseLib.Abstracts;
using HatsuneMiku.HatsuneMikuCode.Extensions;
using Godot;

namespace HatsuneMiku.HatsuneMikuCode.Character;

public class HatsuneMikuPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => HatsuneMiku.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}