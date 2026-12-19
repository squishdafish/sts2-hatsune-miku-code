using HatsuneMiku.HatsuneMikuCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using HatsuneMiku.HatsuneMikuCode.Character;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;


namespace HatsuneMiku.HatsuneMikuCode.Cards;


[Pool(typeof(HatsuneMikuCardPool))]

public class Twintails() : HatsuneMikuCard(1, // sets cost, type, rarity, and target type 
    CardType.Skill, CardRarity.Basic,
    TargetType.Self) // self, anyenemy, allenemies, randomenemy, anyplayer, anyally, allallies
{

    protected override IEnumerable<DynamicVar> CanonicalVars => [ // set the vars of the card; in this case, block and times repeated.
        new BlockVar(5M, ValueProp.Move), new RepeatVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Twintails twintails = this; // instance card? 
        await CreatureCmd.TriggerAnim(twintails.Owner.Creature, "Cast", twintails.Owner.Character.CastAnimDelay); //wait for the card cast animation
        int blockGains = 1; // default number
        blockGains += twintails.DynamicVars.Repeat.IntValue; // block gains increased by the number of repeats; in this case, 1, meaning it repeats twice.
        for (int i = 0; i < blockGains; ++i) // simple iterating for loop
        {
            Decimal num = await CreatureCmd.GainBlock(twintails.Owner.Creature, twintails.DynamicVars.Block, play); // the owner of the card gains block equal to the card's block, play the card.
        }
    }
    

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(4M);
}