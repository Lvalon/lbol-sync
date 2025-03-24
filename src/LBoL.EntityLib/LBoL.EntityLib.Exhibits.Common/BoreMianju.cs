using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class BoreMianju : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
		HandleBattleEvent(Battle.Player.TurnEnding, (UnitEventArgs _) =>
		{
			Counter = 0;
			Active = false;
		});
	}

	protected override void OnLeaveBattle()
	{
		Counter = 0;
		Active = false;
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Owner.IsInTurn && args.Card.CardType == CardType.Attack)
		{
			Counter = (Counter + 1) % Value1;
			if (Counter == 1)
			{
				Active = true;
			}
			if (Counter == 0)
			{
				NotifyActivating();
				yield return new ApplyStatusEffectAction<Firepower>(Owner, Value2);
				Active = false;
			}
		}
	}
}
