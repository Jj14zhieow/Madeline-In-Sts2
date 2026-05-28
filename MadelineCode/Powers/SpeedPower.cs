using Madeline.MadelineCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Madeline.MadelineCode.Powers;

public class SpeedPower() : MadelinePower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override object InitInternalData() => new SpeedPower.Data();
    
    public override bool AllowNegative => false;

    public override Task BeforeAttack(AttackCommand command)
    {
        if (command.Attacker != this.Owner || !command.DamageProps.IsPoweredAttack())
            return Task.CompletedTask;

        var internalData = GetInternalData<Data>();
        if (internalData.AttackCommandToModify != null ||
            command.ModelSource != null && command.ModelSource is not CardModel ||
            !command.DamageProps.IsPoweredAttack())
            return Task.CompletedTask;
        internalData.AttackCommandToModify = command;
        internalData.AmountWhenAttackStarted = this.Amount;
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource)
    {
        if (this.Owner != dealer || !props.IsPoweredAttack())
            return 1M;

        var internalData = GetInternalData<Data>();
        if ((internalData.AttackCommandToModify != null && cardSource != null &&
            cardSource != internalData.AttackCommandToModify.ModelSource) ||
            (internalData.AttackCommandToModify != null && internalData.AttackCommandToModify.Attacker != dealer))
            return 1M;

        return 0.01M * internalData.AmountWhenAttackStarted;
    }

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        var internalData = GetInternalData<Data>();
        if (command != internalData.AttackCommandToModify)
            return;
        var offset = internalData.AmountWhenAttackStarted > MaxOffset ? -MaxOffset : -internalData.AmountWhenAttackStarted;
        await PowerCmd.ModifyAmount(choiceContext, this, offset, null, null);
    }

    public override Task BeforeBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (creature != this.Owner || !props.IsPoweredCardOrMonsterMoveBlock() ||
            (cardSource != null && !cardSource.Tags.Contains(CardTag.Defend)))
            return Task.CompletedTask;

        var internalData = GetInternalData<Data>();
        internalData.AmountWhenBlockGained = this.Amount;
        return Task.CompletedTask;
    }

    public override decimal ModifyBlockMultiplicative(Creature target, decimal block, ValueProp props, CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (this.Owner != target || !props.IsPoweredCardOrMonsterMoveBlock() ||
            (cardSource != null && !cardSource.Tags.Contains(CardTag.Defend)))
            return 1M;

        var internalData = GetInternalData<Data>();
        return 0.01M * internalData.AmountWhenBlockGained;
    }

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (this.Owner != creature || !props.IsPoweredCardOrMonsterMoveBlock() ||
            (cardSource != null && !cardSource.Tags.Contains(CardTag.Defend)))
            return;
        var internalData = GetInternalData<Data>();
        var offset = internalData.AmountWhenBlockGained > MaxOffset ? -MaxOffset : -internalData.AmountWhenBlockGained;
        await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), this, offset, null, null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy)
            return;
        await PowerCmd.Remove(this);
    }

    private class Data
    {
        public AttackCommand? AttackCommandToModify;
        public int AmountWhenAttackStarted;
        public int AmountWhenBlockGained;
    }

    private const decimal MaxOffset = 100M;
}