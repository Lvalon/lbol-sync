using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class Blizzard : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		foreach (BattleAction item in DebuffAction<Cold>(Battle.AllAliveEnemies, 0, 0, 0, 0, startAutoDecreasing: true, 0.03f))
		{
			yield return item;
		}
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		Card card = Battle.DrawZone.LastOrDefault();
		if (card != null)
		{
			yield return PerformAction.ViewCard(card);
			if (card.Config.Colors.Contains(ManaColor.Blue))
			{
				yield return BuffAction<ExtraBlizzard>(RawDamage);
			}
		}
	}
}
