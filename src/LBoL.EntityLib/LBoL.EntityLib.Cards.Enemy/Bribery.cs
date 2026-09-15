using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.EntityLib.StatusEffects.Enemy;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Enemy;

[UsedImplicitly]
public sealed class Bribery : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<EnemyUnit> list = Battle.EnemyGroup.Where((EnemyUnit u) => u is Long && u.IsAlive).ToList();
		if (list.Count > 1)
		{
			Debug.LogWarning("Multiple Long exists");
			yield break;
		}
		if (list.Count == 0)
		{
			Debug.LogWarning("Bribery is used while no Long");
			yield break;
		}
		EnemyUnit longUnit = list.First();
		yield return PerformAction.Chat(longUnit, ("Chat.LongBribery" + (Battle.BattleCardUsageHistory.Count((Card card) => card is Bribery) % 2 + 1)).LocalizeWithChar(GameRun), 3f);
		yield return DebuffAction<LongEscape>(longUnit, 80);
		yield return DebuffAction<FirepowerNegative>(longUnit, 1);
	}
}
