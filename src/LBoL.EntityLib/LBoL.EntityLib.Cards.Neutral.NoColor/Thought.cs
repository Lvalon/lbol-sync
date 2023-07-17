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
using LBoL.EntityLib.StatusEffects.Koishi;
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
		DanmakuMBTIse statusEffect = Battle.Player.GetStatusEffect<DanmakuMBTIse>();
		if (statusEffect == null)
		{
			foreach (var (item, cardConfig) in Library.EnumerateCardTypes())
			{
				if (cardConfig.Cost.Amount == 2 && !cardConfig.IsXCost && cardConfig.IsPooled && cardConfig.DebugLevel == 0)
				{
					list.Add(item);
				}
			}
		}
		else
		{
			List<ManaColor> list2 = statusEffect.SelectedMana.EnumerateColors().ToList();
			foreach (var (item2, cardConfig2) in Library.EnumerateCardTypes())
			{
				if (cardConfig2.Cost.Amount != 2 || cardConfig2.IsXCost || !cardConfig2.IsPooled || cardConfig2.DebugLevel != 0)
				{
					continue;
				}
				bool flag = true;
				foreach (ManaColor color in cardConfig2.Colors)
				{
					if (!list2.Contains(color))
					{
						flag = false;
					}
				}
				if (flag)
				{
					list.Add(item2);
				}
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
