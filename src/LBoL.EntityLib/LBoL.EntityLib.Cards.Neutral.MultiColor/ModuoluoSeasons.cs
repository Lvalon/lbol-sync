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
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Character.Cirno;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Neutral.MultiColor;

[UsedImplicitly]
public sealed class ModuoluoSeasons : Card
{
	private readonly List<Type> _types = new List<Type>
	{
		typeof(UManaCard),
		typeof(RManaCard),
		typeof(SummerFlower)
	};

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Value1 > 0)
		{
			yield return BuffAction<Firepower>(Value1);
		}
		int total = Battle.MaxHand - Battle.HandZone.Count;
		List<Type> types = _types.ToList();
		while (total > 0)
		{
			int num = Math.Min(5, total);
			total -= num;
			List<Card> list = new List<Card>();
			for (int i = 0; i < num; i++)
			{
				types.Shuffle(GameRun.BattleCardRng);
				list.Add(Library.CreateCard(types[0]));
			}
			yield return new AddCardsToHandAction(list, AddCardsType.OneByOne);
		}
	}
}
