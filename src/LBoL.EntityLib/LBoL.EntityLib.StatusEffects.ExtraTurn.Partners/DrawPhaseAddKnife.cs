using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.StatusEffects.ExtraTurn.Partners;

[UsedImplicitly]
public sealed class DrawPhaseAddKnife : ExtraTurnPartner
{
	protected override void OnAdded(Unit unit)
	{
		ThisTurnActivating = false;
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			if (Battle.Player.IsExtraTurn && !Battle.Player.IsSuperExtraTurn && Battle.Player.GetStatusEffectExtend<ExtraTurnPartner>() == this)
			{
				ThisTurnActivating = true;
			}
		});
		HandleOwnerEvent(Battle.Predraw, OnPredraw);
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (ThisTurnActivating)
		{
			yield return new AddCardsToHandAction(Library.CreateCards<Knife>(Limit));
			yield return new RemoveStatusEffectAction(this);
		}
	}

	private void OnPredraw(CardEventArgs args)
	{
		if (ThisTurnActivating && args.Cause == ActionCause.TurnStart)
		{
			args.CancelBy(this);
		}
	}
}
