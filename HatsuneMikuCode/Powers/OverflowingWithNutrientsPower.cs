using HatsuneMiku.HatsuneMikuCode.Cards;
using HatsuneMiku.HatsuneMikuCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using static HatsuneMiku.HatsuneMikuCode.CustomHook;

namespace HatsuneMiku.HatsuneMikuCode.Powers;

public class OverflowingWithNutrientsPower : HatsuneMikuPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
}