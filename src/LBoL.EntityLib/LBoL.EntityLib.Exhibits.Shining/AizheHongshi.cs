using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Other.Enemy;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class AizheHongshi : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnEnded, OnPlayerTurnEnded);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnded(GameEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<Firepower>(Owner, Value1);
			List<Card> list = new List<Card>();
			for (int i = 0; i < Value2; i++)
			{
				list.Add(Library.CreateCard<Riguang>());
			}
			yield return new AddCardsToDiscardAction(list);
		}
	}
}
