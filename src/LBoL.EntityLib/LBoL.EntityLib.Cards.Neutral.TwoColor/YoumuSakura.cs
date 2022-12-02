using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class YoumuSakura : Card
{
	protected override int AdditionalDamage => Battle.ExileZone.Count;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Graze>(Value1);
		for (int i = 0; i < Value2; i++)
		{
			yield return AttackAction(selector);
		}
	}
}
