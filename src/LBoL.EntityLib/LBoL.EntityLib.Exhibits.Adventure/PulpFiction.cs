using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class PulpFiction : Exhibit
{
	protected override void OnEnterBattle()
	{
		Counter = Value2;
		ReactBattleEvent(Owner.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Counter <= 0)
		{
			yield break;
		}
		int counter = Counter - 1;
		Counter = counter;
		if (Battle.DrawZone.Count > 0)
		{
			NotifyActivating();
			for (int i = 0; i < Value1; i++)
			{
				Card card = Battle.DrawZone.LastOrDefault();
				if (card != null)
				{
					yield return new MoveCardAction(card, CardZone.Hand);
				}
			}
		}
		if (Counter == 1)
		{
			Blackout = true;
		}
	}

	protected override void OnLeaveBattle()
	{
		if (Counter > 0)
		{
			Counter = 0;
		}
		Blackout = false;
	}
}
