using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.EntityLib.Exhibits.Seija;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Enemy.Seija;

public sealed class MadokaBowSe : SeijaSe
{
	private readonly RepeatableRandomPool<Type> _pool1 = new RepeatableRandomPool<Type>
	{
		typeof(Riguang),
		typeof(Yueguang),
		typeof(Xuanguang),
		typeof(Xingguang)
	};

	private readonly RepeatableRandomPool<Type> _pool2 = new RepeatableRandomPool<Type>
	{
		typeof(Riguang),
		typeof(Yueguang),
		typeof(Xuanguang),
		typeof(Chunguang)
	};

	protected override Type ExhibitType => typeof(MadokaBow);

	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		int num = Level / 2;
		int num2 = num;
		int discardCount = num;
		if (Level % 2 != 0)
		{
			if (GameRun.EnemyBattleRng.NextFloat(0f, 1f) < 0.5f)
			{
				num2++;
			}
			else
			{
				int num3 = discardCount + 1;
				discardCount = num3;
			}
		}
		if (num2 > 3 || discardCount > 3)
		{
			Debug.LogWarning("Too high level for MadokaBow.");
		}
		RepeatableRandomPool<Type> source = _pool1;
		if (Owner is LBoL.EntityLib.EnemyUnits.Character.Seija { ItemCount: >=3 })
		{
			source = _pool2;
		}
		RandomPoolEntry<Type>[] source2 = source.SampleManyOrAll(Level, GameRun.EnemyBattleRng);
		List<Card> cards = source2.Select((RandomPoolEntry<Type> type) => Library.CreateCard(type.Elem)).ToList();
		if (num2 > 0)
		{
			yield return new AddCardsToDrawZoneAction(cards.Take(num2), DrawZoneTarget.Random);
		}
		if (discardCount > 0)
		{
			yield return new AddCardsToDiscardAction(cards.TakeLast(discardCount));
		}
	}
}
