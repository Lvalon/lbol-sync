using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Uncommon;

[UsedImplicitly]
public sealed class DiyinLeigu : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
		HandleBattleEvent(Battle.Player.TurnEnding, (UnitEventArgs _) =>
		{
			Counter = 0;
		});
	}

	protected override void OnLeaveBattle()
	{
		Counter = 0;
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Owner.IsInTurn && args.Card.CardType == CardType.Defense)
		{
			Counter = (Counter + 1) % Value1;
			if (Counter == 0)
			{
				NotifyActivating();
				yield return new DamageAction(Owner, Battle.EnemyGroup.Alives, DamageInfo.Reaction(Value2), "ExhLeigu");
			}
		}
	}
}
