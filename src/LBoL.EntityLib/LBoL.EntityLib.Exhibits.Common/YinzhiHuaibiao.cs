using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class YinzhiHuaibiao : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Owner.IsInTurn)
		{
			Counter = (Counter + 1) % Value1;
			if (Counter == 0)
			{
				NotifyActivating();
				yield return new GainManaAction(Mana);
			}
		}
	}

	protected override void OnLeaveBattle()
	{
		Counter = 0;
	}
}
