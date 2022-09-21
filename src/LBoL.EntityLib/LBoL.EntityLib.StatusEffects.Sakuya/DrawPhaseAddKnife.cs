using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class DrawPhaseAddKnife : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Predraw, OnPredraw);
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		yield return new AddCardsToHandAction(Library.CreateCards<Knife>(Limit));
		yield return new RemoveStatusEffectAction(this);
	}

	private void OnPredraw(CardEventArgs args)
	{
		if (args.Cause == ActionCause.TurnStart)
		{
			args.CancelBy(this);
		}
	}
}
