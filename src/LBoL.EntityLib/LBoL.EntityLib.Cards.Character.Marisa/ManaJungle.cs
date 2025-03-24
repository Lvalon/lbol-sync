using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class ManaJungle : Card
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
			React(EnterHandReactor());
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		return EnterHandReactor(ensureInHand: false);
	}

	private IEnumerable<BattleAction> EnterHandReactor(bool ensureInHand = true)
	{
		if (!Battle.BattleShouldEnd)
		{
			if (ensureInHand && Zone != CardZone.Hand)
			{
				Debug.LogWarning(Name + " is not in hand.");
				yield break;
			}
			yield return new AddCardsToHandAction(Library.CreateCards<PManaCard>(Value1));
			yield return new ExileCardAction(this);
		}
	}
}
