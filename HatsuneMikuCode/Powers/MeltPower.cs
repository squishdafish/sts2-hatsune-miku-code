using Godot;
using HatsuneMiku.HatsuneMikuCode.Cards;
using HatsuneMiku.HatsuneMikuCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace HatsuneMiku.HatsuneMikuCode.Powers;


public class MeltPower() : HatsuneMikuPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(40M, ValueProp.Unpowered)];

    new HashSet<CardTag> CanonicalTags => [HatsuneMikuCard.Track];
    
    public void SetDamage(Decimal damage)
    {
        this.AssertMutable();
        this.DynamicVars.Damage.BaseValue = damage;
    }

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        MeltPower power = this;
        if (!participants.Contains<Creature>(power.Owner))
            return;
        if (power.Amount > 1)
        {
            await PowerCmd.Decrement((PowerModel) power);
        }
        else
        {
            power.Flash();
            await Cmd.CustomScaledWait(0.2f, 0.4f);
            foreach (Creature hittableEnemy in power.CombatState.HittableEnemies)
            {
                NCombatRoom? instance = NCombatRoom.Instance;
                if (instance != null)
                    instance.CombatVfxContainer.AddChildSafely(NFireSmokePuffVfx.Create(hittableEnemy));
            }
            await Cmd.CustomScaledWait(0.2f, 0.4f);
            IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage(choiceContext, power.CombatState.HittableEnemies, power.DynamicVars.Damage, power.Owner);
            await PowerCmd.Remove(power);
            power.AfterPowerAmountChanged();
        }
    }
    public override async AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
    )
}