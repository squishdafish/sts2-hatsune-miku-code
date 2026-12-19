

using BaseLib.Patches.Content;
using BaseLib.Utils;
using HatsuneMiku.HatsuneMikuCode.Cards;
using HatsuneMiku.HatsuneMikuCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;


namespace HatsuneMiku.HatsuneMikuCode.Cards;


  
[Pool(typeof(TokenCardPool))]

public class Leek() : HatsuneMikuCard(1,
    CardType.Skill, CardRarity.Token,
    TargetType.AnyPlayer)
{
    protected override HashSet<CardTag> CanonicalTags => [HatsuneMikuCard.Leek];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(1), new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext,CardPlay play)
    {
        Leek leek = this;
        await CreatureCmd.TriggerAnim(leek.Owner.Creature, "Cast", leek.Owner.Character.CastAnimDelay); // wait for the owner of leek to do the animation
        foreach (HatsuneMikuPower power in leek.Owner.Creature.Powers.OfType<HatsuneMikuPower>()) // checking for overflowing with nutrients
        {

            if (power.GetType() == typeof(OverflowingWithNutrientsPower)) // if there is overflowing with nutrients,
            {
                await CreatureCmd.Heal(leek.Owner.Creature, 
                    leek.DynamicVars.Heal.BaseValue +
                    power.Amount); // wait for healing the owner of leek, for the base heal value of leek + overflowing with nutrients stacks
                await CardPileCmd.Draw(choiceContext, leek.DynamicVars.Cards.BaseValue, leek.Owner);
                return;
            }
        }
        await CreatureCmd.Heal(leek.Owner.Creature, leek.DynamicVars.Heal.BaseValue); // wait for healing the owner of leek, for the base heal value of leek + overflowing with nutrients stacks
        await CardPileCmd.Draw(choiceContext, leek.DynamicVars.Cards.BaseValue, leek.Owner);
    }

    protected override void OnUpgrade()
    {
        
    }
}