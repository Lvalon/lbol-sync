using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Shop;

[UsedImplicitly]
public sealed class HeijiaoChangpian : Exhibit
{
	private bool _active;

	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
		ReactBattleEvent(Battle.CardDiscarded, OnCardDiscarded);
	}

	private void OnPlayerTurnStarted(UnitEventArgs args)
	{
		_active = true;
	}

	private IEnumerable<BattleAction> OnCardDiscarded(CardEventArgs args)
	{
		if (_active)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
			_active = false;
		}
	}
}
