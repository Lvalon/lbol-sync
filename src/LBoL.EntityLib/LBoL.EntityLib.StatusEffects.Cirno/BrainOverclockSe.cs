using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class BrainOverclockSe : StatusEffect
{
	private bool IsApplying { get; set; }

	protected override void OnAdded(Unit unit)
	{
		IsApplying = true;
		ReactOwnerEvent(Owner.TurnEnding, OnOwnerTurnEnding);
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		ReactOwnerEvent(Battle.CardDiscarded, OnCardDiscarded);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!IsApplying)
		{
			yield return new DrawManyCardAction(2);
		}
		if (Battle.HandZone.Count() > Level)
		{
			yield return new RequestEndPlayerTurnAction();
		}
		IsApplying = false;
	}

	private IEnumerable<BattleAction> OnCardDiscarded(CardEventArgs args)
	{
		yield return new RequestEndPlayerTurnAction();
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnding(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
