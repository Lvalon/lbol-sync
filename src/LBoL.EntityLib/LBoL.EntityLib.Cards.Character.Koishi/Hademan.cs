using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class Hademan : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<HademanSe>(1);
		for (int i = 0; i < Value1; i++)
		{
			Card card = Battle.HandZone.Where((Card c) => c.Cost.Corrected.Amount > 0).Sample(Battle.GameRun.BattleRng);
			if (card != null)
			{
				ManaColor[] components = card.Cost.EnumerateComponents().SampleManyOrAll(Value1, GameRun.BattleRng);
				card.DecreaseBaseCost(ManaGroup.FromComponents(components));
			}
		}
	}
}
