using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class QingeUpgrade : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs args)
	{
		if (args.DieSource != this || args.Unit.HasStatusEffect<Servant>())
		{
			yield break;
		}
		List<Card> list = GameRun.BaseDeck.Where((Card card2) => card2.CanUpgradeAndPositive).ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		Card card = list.Sample(GameRun.GameRunEventRng);
		GameRun.UpgradeDeckCard(card);
		foreach (Card item in Battle.EnumerateAllCards())
		{
			if (item.InstanceId == card.InstanceId)
			{
				if (item.CanUpgrade)
				{
					yield return new UpgradeCardAction(item);
				}
				break;
			}
		}
	}
}
