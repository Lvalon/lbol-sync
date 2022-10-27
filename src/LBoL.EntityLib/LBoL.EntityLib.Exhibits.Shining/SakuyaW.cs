using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class SakuyaW : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter == 1)
		{
			List<Card> list = new List<Card>();
			list.AddRange(Library.CreateCards<Knife>(Value1, upgraded: true));
			yield return new AddCardsToHandAction(list);
		}
	}
}
