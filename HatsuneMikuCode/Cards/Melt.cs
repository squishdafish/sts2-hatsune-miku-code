using BaseLib.Utils;
using HatsuneMiku.HatsuneMikuCode.Cards;
using HatsuneMiku.HatsuneMikuCode.Character;
using HatsuneMiku.HatsuneMikuCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HatsuneMiku.HatsuneMikuCode.Cards;

[Pool(typeof(HatsuneMikuCardPool))]
public class Melt() : HatsuneMikuCard(1,
    CardType.Attack, CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Turns", 10), new DynamicVar("MeltDamage", 50)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Melt cardSource = this;
        (await PowerCmd.Apply<MeltPower>(choiceContext, cardSource.Owner.Creature, cardSource.DynamicVars["Turns"].BaseValue, cardSource.Owner.Creature, cardSource))?.SetDamage(cardSource.DynamicVars["MeltDamage"].BaseValue);
    }

    protected override void OnUpgrade()
    {

    }
}