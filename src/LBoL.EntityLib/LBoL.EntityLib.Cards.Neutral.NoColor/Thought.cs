using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Neutral.NoColor;

[UsedImplicitly]
public sealed class Thought : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		return EnterHandReactor();
	}

	public override IEnumerable<BattleAction> OnMove(CardZone srcZone, CardZone dstZone)
	{
		if (dstZone != CardZone.Hand)
		{
			return null;
		}
		return EnterHandReactor();
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Zone == CardZone.Hand)
		{
			React((LazySequencedReactor)AddToHandReactor);
		}
	}

	private IEnumerable<BattleAction> AddToHandReactor()
	{
		NotifyActivating();
		foreach (BattleAction item in EnterHandReactor())
		{
			yield return item;
		}
	}

	private IEnumerable<BattleAction> EnterHandReactor()
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		if (Zone != CardZone.Hand)
		{
			Debug.LogWarning(Name + " is not in hand.");
			yield break;
		}
		yield return new ExileCardAction(this);
		List<Type> list = new List<Type>();
		foreach (var (item, cardConfig) in Library.EnumerateCardTypes())
		{
			if (cardConfig.Cost.Amount == 2 && !cardConfig.IsXCost && cardConfig.IsPooled)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			Debug.Log("No auto exile card in library found");
			yield break;
		}
		Card card = Library.CreateCard(list.Sample(Battle.GameRun.BattleCardRng));
		card.SetTurnCost(Mana);
		card.IsEthereal = true;
		card.IsExile = true;
		yield return new AddCardsToHandAction(card);
	}
}
