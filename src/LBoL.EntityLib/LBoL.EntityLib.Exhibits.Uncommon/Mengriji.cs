using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Uncommon;

[UsedImplicitly]
public sealed class Mengriji : Exhibit
{
	private bool _active;

	protected override void OnEnterBattle()
	{
		_active = false;
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Defense)
		{
			_active = false;
		}
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (_active)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
		}
		_active = true;
	}
}
