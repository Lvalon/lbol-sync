using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class UseCardAction : BattleAction
{
	private Interaction _precondition;

	public CardUsingEventArgs Args { get; }

	public override bool IsModified => Args.IsModified;

	public override string[] Modifiers => Args.Modifiers;

	public override CancelCause CancelCause => Args.CancelCause;

	public override bool IsCanceled => Args.IsCanceled;

	internal UseCardAction(Card card, UnitSelector selector, ManaGroup consumingMana)
	{
		Args = new CardUsingEventArgs
		{
			Card = card,
			Selector = selector,
			ConsumingMana = consumingMana
		};
	}

	public override BattleAction SetCause(ActionCause cause)
	{
		base.SetCause(cause);
		Args.Cause = cause;
		return this;
	}

	public override BattleAction SetSource(GameEntity source)
	{
		base.SetSource(source);
		Args.ActionSource = Source;
		return this;
	}

	public override void ClearModifiers()
	{
		Args.ClearModifiers();
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("CardUsing", Args, Battle.CardUsing);
		yield return CreatePhase("Precondition", () =>
		{
			_precondition = Args.Card.Precondition();
			if (_precondition != null)
			{
				_precondition.Source = Args.Card;
				React(new InteractionAction(_precondition, canCancel: true));
			}
		});
		yield return CreatePhase("CardUse/Canceled", () =>
		{
			Interaction precondition = _precondition;
			if (precondition != null && precondition.IsCanceled)
			{
				Battle.CardUsingCanceled.Execute(Args);
				Args.ForceCancelBecause(CancelCause.UserCanceled);
			}
			else
			{
				Args.CanCancel = false;
				Card card = Args.Card;
				card.PlayInTriggered = card.Triggered;
				Battle.MoveCardToPlayArea(card);
				int? moneyCost = card.Config.MoneyCost;
				if (moneyCost.HasValue)
				{
					int valueOrDefault = moneyCost.GetValueOrDefault();
					Battle.React(new ConsumeMoneyAction(valueOrDefault), card, ActionCause.CardUse);
				}
				Battle.React(new ConsumeManaAction(Args.ConsumingMana), card, ActionCause.CardUse);
			}
		}, hasViewer: true);
		List<DamageAction> damageActions = new List<DamageAction>();
		yield return CreatePhase("CardAction", () =>
		{
			Interaction precondition = _precondition;
			if (precondition == null || !precondition.IsCanceled)
			{
				Card card = Args.Card;
				Battle.React(new Reactor(card.GetActions(Args.Selector, Args.ConsumingMana, _precondition, damageActions)), card, ActionCause.Card);
			}
		});
		if (damageActions.Count > 0)
		{
			yield return CreatePhase("Statistics", () =>
			{
				Battle.React(new StatisticalTotalDamageAction(damageActions), Args.Card, ActionCause.Card);
			});
		}
		yield return CreatePhase("AfterUse", () =>
		{
			IEnumerable<BattleAction> enumerable = Args.Card.AfterUseAction();
			if (enumerable != null)
			{
				Battle.React(new Reactor(enumerable), null, ActionCause.CardUse);
			}
		});
		yield return CreatePhase("Record", () =>
		{
			Battle.RecordCardUsage(Args.Card);
		});
		yield return CreateEventPhase("CardUsed", Args, Battle.CardUsed);
	}

	public override string ExportDebugDetails()
	{
		return Args.ExportDebugDetails();
	}
}
