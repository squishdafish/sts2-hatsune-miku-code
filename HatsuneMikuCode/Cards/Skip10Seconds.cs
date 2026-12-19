using BaseLib.Abstracts;
using Godot;
using HatsuneMiku.HatsuneMikuCode.Cards;
using HatsuneMiku.HatsuneMikuCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace HatsuneMiku.HatsuneMikuCode.Cards;

// does not work
public class Skip10Seconds() : HatsuneMikuCard(0,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("MeasureSkip", 1)];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Skip10Seconds skip10Seconds = this;
        
        foreach (HatsuneMikuPower power in skip10Seconds.Owner.Creature.Powers.OfType<HatsuneMikuPower>())
        {
            if (power.CanonicalTags.Contains(HatsuneMikuCard.Track)) // finally check tags
            { 
                await PowerCmd.ModifyAmount(choiceContext, power, DynamicVars["MeasureSkip"].BaseValue, skip10Seconds.Owner.Creature, this);
                await PowerCmd.Decrement(power);
                await PowerCmd.Decrement(power);
                await PowerCmd.Decrement(power);
            }
            
            else if (power.GetType() == typeof(MeltPower))
            {
                await PowerCmd.ModifyAmount(choiceContext, power, DynamicVars["MeasureSkip"].BaseValue, skip10Seconds.Owner.Creature, this);
            }
        }

    }

    protected override void OnUpgrade() => this.DynamicVars["MeasureSkip"].UpgradeValueBy(1M);
}