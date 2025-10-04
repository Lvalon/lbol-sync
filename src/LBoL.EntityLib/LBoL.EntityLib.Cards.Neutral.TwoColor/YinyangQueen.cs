using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Reimu;
using LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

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

	public override IEnumerable<BattleAction> OnTurnEndingInHand()
	{
		return GetPassiveActions();
	}

	public override IEnumerable<BattleAction> GetPassiveActions()
	{
		if (!Summoned || Battle.BattleShouldEnd)
		{
			yield break;
		}
		NotifyActivating();
		Loyalty += PassiveCost;
		for (int i = 0; i < Battle.FriendPassiveTimes; i++)
		{
			if (Battle.BattleShouldEnd)
			{
				yield break;
			}
			yield return DefenseAction(Value2, Value2, BlockShieldType.Direct, cast: false);
		}
		yield return new SpecialResolveAction(this);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null || ((MiniSelectCardInteraction)precondition).SelectedCard.FriendToken == FriendToken.Active)
		{
			Loyalty += ActiveCost;
			yield return SkillAnime;
			List<Card> list = new List<Card>();
			_types.Shuffle(GameRun.BattleCardRng);
			for (int i = 0; i < Value1; i++)
			{
				list.Add(Library.CreateCard(_types[i]));
			}
			yield return new AddCardsToHandAction(list);
			yield break;
		}
		Loyalty += UltimateCost;
		UltimateUsed = true;
		yield return SpellAnime;
		yield return BuffAction<YinyangQueenSe>(1);
		List<Card> list2 = new List<Card>();
		_types.Shuffle(GameRun.BattleCardRng);
		for (int j = 0; j < Value1; j++)
		{
			list2.Add(Library.CreateCard(_types[j]));
		}
		yield return new AddCardsToHandAction(list2);
	}
}
