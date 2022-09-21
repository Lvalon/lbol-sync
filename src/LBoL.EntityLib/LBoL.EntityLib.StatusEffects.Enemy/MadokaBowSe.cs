using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class MadokaBowSe : StatusEffect
{
	private readonly RepeatableRandomPool<Type> _normalPool = new RepeatableRandomPool<Type>
	{
		typeof(Riguang),
		typeof(Yueguang),
		typeof(Xingguang),
		typeof(Xuanguang)
	};

	private readonly RepeatableRandomPool<Type> _hardPool = new RepeatableRandomPool<Type>
	{
		typeof(Riguang),
		typeof(Yueguang),
		typeof(Xuanguang)
	};

	private readonly RepeatableRandomPool<Type> _lunaticPool = new RepeatableRandomPool<Type>
	{
		typeof(Riguang),
		typeof(Yueguang),
		typeof(Xuanguang),
		typeof(Chunguang)
	};

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
		React(FirstGain(unit));
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		if (Level > 3)
		{
			Debug.LogError("Too high level for MadokaBow.");
		}
		List<Card> cards = (from type in (GameRun.Difficulty switch
			{
				GameDifficulty.Hard => (IEnumerable<RandomPoolEntry<Type>>)_hardPool, 
				GameDifficulty.Lunatic => _lunaticPool, 
				_ => _normalPool, 
			}).SampleManyOrAll(Level, GameRun.EnemyBattleRng)
			select Library.CreateCard(type.Elem)).ToList();
		yield return new AddCardsToDrawZoneAction(cards, DrawZoneTarget.Random);
	}

	private IEnumerable<BattleAction> FirstGain(Unit unit)
	{
		yield return PerformAction.EffectMessage(unit, "SeijaExhibitLoop", "OnPropertyChanged", this);
	}
}
