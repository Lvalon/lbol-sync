using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class MoodAttack : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.MoodChanged, OnPlayerMoodChanged);
	}

	private IEnumerable<BattleAction> OnPlayerMoodChanged(MoodChangeEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Zone == CardZone.Discard && Battle.HandZone.Count < Battle.MaxHand)
		{
			yield return new MoveCardAction(this, CardZone.Hand);
		}
	}
}
