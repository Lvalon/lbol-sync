using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Cirno.FairySupport;
using LBoL.EntityLib.Cards.Other.Enemy;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FairyEzuoju : Card
{
	private List<Card> FairySupportCards
	{
		get
		{
			List<Card> list = new List<Card>();
			if (Battle.TurnMana.HasColor(ManaColor.Green))
			{
				list.Add(Library.CreateCard<FairySupportDaiyo>());
				list.Add(Library.CreateCard<FairySupportLarva>());
				list.Add(Library.CreateCard<FairySupportLily>());
			}
			if (Battle.TurnMana.HasColor(ManaColor.Red))
			{
				list.Add(Library.CreateCard<FairySupportSunny>());
				list.Add(Library.CreateCard<FairySupportClown>());
			}
			if (Battle.TurnMana.HasColor(ManaColor.Black))
			{
				list.Add(Library.CreateCard<FairySupportStar>());
			}
			if (Battle.TurnMana.HasColor(ManaColor.White))
			{
				list.Add(Library.CreateCard<FairySupportLuna>());
			}
			return list;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = new List<Card>();
		for (int i = 0; i < Value1; i++)
		{
			Card card = FairySupportCards.Sample(Battle.GameRun.BattleRng);
			card.IsReplenish = true;
			list.Add(card);
		}
		yield return new AddCardsToDiscardAction(list);
		yield return new AddCardsToDiscardAction(Library.CreateCards<BlackResidue>(Value2));
	}
}
