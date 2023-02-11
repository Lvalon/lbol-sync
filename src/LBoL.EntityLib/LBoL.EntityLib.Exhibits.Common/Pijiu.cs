using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Other.Adventure;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Pijiu : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter == 1)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<TempFirepower>(Owner, Value1);
			List<Card> list = new List<Card>();
			list.AddRange(Library.CreateCards<Xiaozhuo>(Value2));
			yield return new AddCardsToHandAction(list);
		}
	}
}
