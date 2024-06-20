using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.MultiColor;

[UsedImplicitly]
public sealed class AnimalSpirit : Card
{
	private enum AnimalType
	{
		Wolf,
		Otter,
		Eagle
	}

	private readonly List<AnimalType> _types = new List<AnimalType>
	{
		AnimalType.Wolf,
		AnimalType.Otter,
		AnimalType.Eagle
	};

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Value1 > 0)
		{
			yield return new DrawManyCardAction(Value1);
		}
		foreach (Card item in Battle.HandZone)
		{
			List<AnimalType> list = _types.ToList();
			if (item.IsEcho || !item.CanBeDuplicated)
			{
				list.Remove(AnimalType.Wolf);
			}
			if (item.IsReplenish)
			{
				list.Remove(AnimalType.Otter);
			}
			if (item.Cost == Mana)
			{
				list.Remove(AnimalType.Eagle);
			}
			if (list.Count > 0)
			{
				switch (list.Sample(BattleRng))
				{
				case AnimalType.Wolf:
					item.IsEcho = true;
					break;
				case AnimalType.Otter:
					item.IsReplenish = true;
					break;
				case AnimalType.Eagle:
					item.SetTurnCost(Mana);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}
	}
}
