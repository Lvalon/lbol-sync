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
using LBoL.EntityLib.StatusEffects.Enemy;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Other.Enemy;

[UsedImplicitly]
public sealed class LoveLetter : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<EnemyUnit> list = Battle.EnemyGroup.Where((EnemyUnit u) => u is LoveGirl && u.IsAlive).ToList();
		if (list.Count > 1)
		{
			Debug.LogWarning("Multiple LoveGirl exists");
			yield break;
		}
		if (list.Count == 0)
		{
			Debug.LogWarning("Payment is used while no LoveGirl");
			yield break;
		}
		EnemyUnit loveGirl = list.First();
		if (!Battle.BattleCardUsageHistory.Any((Card card) => card is LoveLetter))
		{
			yield return PerformAction.Chat(Battle.Player, "Chat.LoveGirlPlayer".Localize(), 2f);
			yield return PerformAction.Chat(loveGirl, "Chat.LoveGirlRespond".Localize(), 2f, 1.5f);
		}
		yield return DebuffAction<LoveGirlDamageIncrease>(loveGirl, 1);
	}
}
