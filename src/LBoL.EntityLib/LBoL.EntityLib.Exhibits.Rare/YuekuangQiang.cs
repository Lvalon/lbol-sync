using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Rare;

[UsedImplicitly]
public sealed class YuekuangQiang : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardDiscarded, OnCardDiscarded);
	}

	private IEnumerable<BattleAction> OnCardDiscarded(CardEventArgs args)
	{
		if (Battle.Player.IsInTurn)
		{
			NotifyActivating();
			yield return new DamageAction(Battle.Player, Battle.RandomAliveEnemy, DamageInfo.Reaction(Value1), "ExhYuekuang");
		}
	}
}
