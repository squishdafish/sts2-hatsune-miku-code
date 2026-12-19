using BaseLib.Abstracts;
using BaseLib.Utils;
using HatsuneMiku.HatsuneMikuCode.Character;

namespace HatsuneMiku.HatsuneMikuCode.Potions;

[Pool(typeof(HatsuneMikuPotionPool))]
public abstract class HatsuneMikuPotion : CustomPotionModel;