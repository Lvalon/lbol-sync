using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class EndPlayerTurnAction : BattleAction
{
	public UnitEventArgs Args { get; }

	public Unit Unit { get; }

	public override bool IsModified => Args.IsModified;

	public override string[] Modifiers => Array.Empty<string>();

	public override bool IsCanceled => false;

	public override CancelCause CancelCause => CancelCause.None;

	internal EndPlayerTurnAction(Unit unit)
	{
		Unit = unit;
		Args = new UnitEventArgs
		{
			Unit = unit,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("OutTurn", () =>
		{
			Battle.Player.IsInTurn = false;
		});
		List<Card> list = Battle.HandZone.ToList();
		foreach (Card card in list)
		{
			if (card.Zone != CardZone.Hand)
			{
				continue;
			}
			IEnumerable<BattleAction> reactor = card.OnTurnEndingInHand();
			if (reactor == null)
			{
				continue;
			}
			List<DamageAction> damageActions = new List<DamageAction>();
			yield return CreatePhase("SpecialHandInTurnEnding", () =>
			{
				React(new Reactor(StatisticalTotalDamageAction.WrapReactorWithStats(reactor, damageActions)), card, ActionCause.Card);
			});
			if (damageActions.NotEmpty())
			{
				yield return CreatePhase("Statistics", () =>
				{
					Battle.React(new StatisticalTotalDamageAction(damageActions), card, ActionCause.Card);
				});
			}
		}
		yield return CreateEventPhase("TurnEnding", Args, Battle.Player.TurnEnding);
		yield return CreatePhase("Main", Battle.EndPlayerTurn, hasViewer: true);
		if (Battle.DrawAfterDiscard > 0)
		{
			int draw = Battle.DrawAfterDiscard;
			Battle.DrawAfterDiscard = 0;
			yield return CreatePhase("SpecialDrawInTurnEnded", () =>
			{
				Battle.React(new DrawManyCardAction(draw), null, ActionCause.TurnEnd);
			});
		}
		yield return CreatePhase("DecreaseDuration", () =>
		{
			Battle.TurnEndDecreaseDuration(Unit);
		});
		yield return CreateEventPhase("TurnEnded", Args, Battle.Player.TurnEnded);
		foreach (Card item in Battle.EnumerateAllCards())
		{
			if (item.IsPlentiful)
			{
				item.PlentifulHappenThisTurn = false;
			}
		}
	}

	public override void ClearModifiers()
	{
		Args.ClearModifiers();
	}

	public override string ExportDebugDetails()
	{
		return Args.ExportDebugDetails();
	}
}
