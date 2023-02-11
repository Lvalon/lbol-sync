using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Reimu;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class YinyangQueen : Card
{
	private readonly List<Type> _types = new List<Type>
	{
		typeof(YinyangCard),
		typeof(ShuihuoCard),
		typeof(FengleiCard),
		typeof(ShanyuCard)
	};

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = new List<Card>();
		_types.Shuffle(GameRun.BattleCardRng);
		for (int i = 0; i < Value1; i++)
		{
			list.Add(Library.CreateCard(_types[i]));
		}
		yield return new AddCardsToHandAction(list);
	}
}
