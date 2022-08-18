using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class FangxiangHeal : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Battle.DiscardZone.Count > 0)
		{
			List<Card> list = Battle.DiscardZone.SampleManyOrAll(Value1, GameRun.BattleRng).ToList();
			int count = list.Count;
			yield return new ExileManyCardAction(list);
			yield return HealAction(count * Value2);
		}
	}
}
