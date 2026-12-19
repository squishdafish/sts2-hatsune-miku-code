using HatsuneMiku.HatsuneMikuCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;

namespace HatsuneMiku.HatsuneMikuCode;

public class CustomHook
{
    private static Decimal ModifyHealingInternal(
        IRunState runState,
        ICombatState? combatState,
        Creature? target,
        Creature? dealer,
        Decimal healing,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay,
        out List<AbstractModel> modifiers)
    {
        Decimal amount = healing;
        List<AbstractModel> abstractModelList = new List<AbstractModel>();
        foreach (AbstractModel iterateHookListener in runState.IterateHookListeners(combatState))
        {
            Decimal num = ModifyHealingAdditive(target, amount, dealer, cardSource, cardPlay);
            amount += num;
            if (num != 0M)
                abstractModelList.Add(iterateHookListener);
        }
        modifiers = abstractModelList;
        return amount;
    }

    static decimal ModifyHealingAdditive(Creature? target, decimal amount, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        return 0M;
    }
}
