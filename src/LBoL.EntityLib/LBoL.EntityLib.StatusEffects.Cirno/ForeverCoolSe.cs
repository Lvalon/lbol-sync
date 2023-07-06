using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class ForeverCoolSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		foreach (EnemyUnit allAliveEnemy in Battle.AllAliveEnemies)
		{
			HandleOwnerEvent(allAliveEnemy.StatusEffectAdded, OnEnemyStatusEffectAdded);
		}
		HandleOwnerEvent(Battle.EnemySpawned, OnEnemySpawned);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		Card card = args.Card;
		if (card.CardType == CardType.Friend && !card.Summoning)
		{
			NotifyActivating();
			EnemyUnit[] array = Battle.AllAliveEnemies.SampleManyOrAll(Level, GameRun.BattleRng);
			EnemyUnit[] array2 = array;
			foreach (EnemyUnit target in array2)
			{
				yield return new ApplyStatusEffectAction<Cold>(target);
			}
		}
	}

	private void OnEnemyStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		if (Battle.BattleShouldEnd || !(args.Effect is Cold))
		{
			return;
		}
		List<Card> list = Battle.HandZone.Where((Card card) => card.CardType == CardType.Friend && card.Loyalty < 9).ToList();
		if (list.Count > 0)
		{
			NotifyActivating();
			Card[] array = list.SampleManyOrAll(Level, GameRun.BattleRng);
			foreach (Card obj in array)
			{
				obj.NotifyActivating();
				obj.Loyalty++;
			}
		}
	}

	private void OnEnemySpawned(UnitEventArgs args)
	{
		HandleOwnerEvent(args.Unit.StatusEffectAdded, OnEnemyStatusEffectAdded);
	}
}
