using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class QingeUpgrade : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private void OnEnemyDied(DieEventArgs args)
	{
		if (args.DieSource == this && !args.Unit.HasStatusEffect<Servant>())
		{
			Card thisInDeck = GameRun.GetDeckCardByInstanceId(InstanceId);
			List<Card> list = GameRun.BaseDeck.Where((Card card) => card.CanUpgradeAndPositive && card != thisInDeck).ToList();
			if (list.Count > 0)
			{
				GameRun.UpgradeDeckCard(list.Sample(GameRun.GameRunEventRng));
			}
		}
	}
}
