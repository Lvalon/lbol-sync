using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class JungleMaster : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (Zone == CardZone.Draw)
		{
			yield return PerformAction.ViewCard(this, CardZone.Draw);
		}
		else
		{
			Debug.LogError("Triggering BattleStarted while not in draw zone");
		}
		yield return DefenseAction(0, Value1, BlockShieldType.Direct, cast: false);
	}
}
