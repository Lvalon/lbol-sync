using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class StartPlayerTurnAction : SimpleAction
{
	public UnitEventArgs Args { get; }

	public Unit Unit { get; }

	public bool IsExtra { get; }

	public override bool IsModified => Args.IsModified;

	public override string[] Modifiers => Args.Modifiers;

	public override bool IsCanceled => false;

	internal StartPlayerTurnAction(Unit unit, bool isExtra)
	{
		Unit = unit;
		IsExtra = isExtra;
		Args = new UnitEventArgs
		{
			Unit = unit,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Viewer", () =>
		{
		}, hasViewer: true);
		yield return CreatePhase("LoseBlock", () =>
		{
			TurnStartDontLoseBlock statusEffect = Unit.GetStatusEffect<TurnStartDontLoseBlock>();
			if (statusEffect != null)
			{
				int level = statusEffect.Level - 1;
				statusEffect.Level = level;
				if (statusEffect.Level == 0)
				{
					React(new RemoveStatusEffectAction(statusEffect));
				}
			}
			else
			{
				React(new LoseBlockShieldAction(Unit, Unit.Block, 0), null, ActionCause.TurnStart);
			}
		});
		yield return CreateEventPhase("TurnStarting", Args, Battle.Player.TurnStarting);
		yield return CreatePhase("DecreaseDuration", () =>
		{
			Battle.TurnStartDecreaseDuration(Battle.Player);
		});
		yield return CreatePhase("Main", () =>
		{
			Battle.StartPlayerTurn();
		});
		List<Card> list = Battle.HandZone.ToList();
		foreach (Card card in list)
		{
			if (card.Zone != CardZone.Hand)
			{
				continue;
			}
			IEnumerable<BattleAction> reactor = card.OnTurnStartedInHand();
			if (reactor == null)
			{
				continue;
			}
			List<DamageAction> damageActions = new List<DamageAction>();
			yield return CreatePhase("SpecialHandInTurnStarted", () =>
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
		yield return CreateEventPhase("TurnStarted", Args, Battle.Player.TurnStarted);
		Battle.PlayerSummonAFriendThisTurn = false;
		yield return CreatePhase("InTurn", () =>
		{
			Battle.Player.IsInTurn = true;
		});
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
