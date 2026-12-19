using HatsuneMiku.HatsuneMikuCode.Cards;
using HatsuneMiku.HatsuneMikuCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace HatsuneMiku.HatsuneMikuCode.Cards;

// maybe softlocks the game
public class OverflowingWithNutrients() : HatsuneMikuCard(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<OverflowingWithNutrientsPower>(2M)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        OverflowingWithNutrients cardSource = this;
        await CreatureCmd.TriggerAnim(cardSource.Owner.Creature, "PowerUp", cardSource.Owner.Character.PowerUpAnimDelay);
        OverflowingWithNutrientsPower? overflowingWithNutrientsPower = await PowerCmd.Apply<OverflowingWithNutrientsPower>(choiceContext, cardSource.Owner.Creature, cardSource.DynamicVars["OverflowingWithNutrientsPower"].BaseValue, cardSource.Owner.Creature, cardSource);
    }

    protected override void OnUpgrade()
    {

    }
}