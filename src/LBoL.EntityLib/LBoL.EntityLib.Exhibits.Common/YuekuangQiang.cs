using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(WeighterType = typeof(YuekuangQiangWeighter))]
public sealed class YuekuangQiang : Exhibit
{
	private class YuekuangQiangWeighter : IExhibitWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.Player.HasExhibit<ShanshuoBishou>())
			{
				return 1f;
			}
			if (gameRun.BaseDeck.Any((Card card) => card.DiscardCard))
			{
				return 1f;
			}
			return 0f;
		}
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardDiscarded, OnCardDiscarded);
	}

	private IEnumerable<BattleAction> OnCardDiscarded(CardEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			EnemyUnit randomAliveEnemy = Battle.RandomAliveEnemy;
			if (randomAliveEnemy != null)
			{
				NotifyActivating();
				yield return new DamageAction(Battle.Player, randomAliveEnemy, DamageInfo.Reaction(Value1), "ExhYuekuang");
			}
		}
	}
}
