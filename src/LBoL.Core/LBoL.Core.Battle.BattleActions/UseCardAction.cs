using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;
using LBoL.Core.Exhibits;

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
		Battle.PlayedCardInManaFreezeLevel = Battle.ManaFreezeLevel;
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
				if (card.CardType == CardType.Friend)
				{
					card.Summoning = !card.Summoned;
				}
				Battle.React(new Reactor(card.GetActions(Args.Selector, Args.ConsumingMana, _precondition, damageActions, card.Summoning)), card, ActionCause.Card);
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
			if (Battle.PlayedCardInManaFreezeLevel > 0)
			{
				List<ManaFreezer> list = new List<ManaFreezer>();
				foreach (Card item2 in Battle.HandZone)
				{
					if (item2 is ManaFreezer item)
					{
						list.Add(item);
					}
				}
				if (list.Count > 0)
				{
					for (int num = Battle.PlayedCardInManaFreezeLevel; num > 0; num--)
					{
						int l = num;
						ManaFreezer manaFreezer = list.FirstOrDefault((ManaFreezer card) => card.FreezeLevel == l);
						if (manaFreezer != null)
						{
							manaFreezer.FreezeTimes--;
							if (manaFreezer.FreezeTimes <= 0)
							{
								Battle.React(new ExileCardAction(manaFreezer), null, ActionCause.CardUse);
							}
							else
							{
								manaFreezer.NotifyActivating();
							}
							break;
						}
					}
				}
				Battle.CheckManaFreeze();
				Battle.PlayedCardInManaFreezeLevel = 0;
			}
			if (Battle.DrawAfterDiscard > 0)
			{
				int drawAfterDiscard = Battle.DrawAfterDiscard;
				Battle.DrawAfterDiscard = 0;
				Battle.React(new DrawManyCardAction(drawAfterDiscard), null, ActionCause.CardUse);
			}
			if (Battle.GameRun.YichuiPiaoFlag > 0 && Battle.HandZone.Count == 0)
			{
				YichuiPiao exhibit = Battle.Player.GetExhibit<YichuiPiao>();
				exhibit.NotifyActivating();
				Battle.React(new DrawCardAction(), exhibit, ActionCause.Exhibit);
			}
			if (Battle.GameRun.IsAutoSeed && Battle.GameRun.JadeBoxes.Empty() && Battle.HandZoneAndPlayArea.Count((Card card) => card.Summoned) >= 9)
			{
				Battle.GameRun.AchievementHandler.UnlockAchievement(AchievementKey.Friend);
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
