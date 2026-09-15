using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Normal;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Enemy;

[UsedImplicitly]
public sealed class Payment : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<EnemyUnit> list = Battle.EnemyGroup.Where((EnemyUnit u) => u is FraudRabbit && u.IsAlive).ToList();
		if (list.Count > 1)
		{
			Debug.LogWarning("Multiple FraudRabbit exists");
			yield break;
		}
		if (list.Count == 0)
		{
			Debug.LogWarning("Payment is used while no FraudRabbit");
			yield break;
		}
		EnemyUnit rabbit = list.First();
		yield return PerformAction.Chat(Battle.Player, "Chat.FraudRabbitPlayer".LocalizeWithChar(GameRun), 3f);
		yield return new EscapeAction(rabbit);
	}
}
