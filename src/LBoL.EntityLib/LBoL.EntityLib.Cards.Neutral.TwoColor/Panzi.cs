using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class Panzi : Card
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

	private IEnumerable<BattleAction> EnterHandReactor()
	{
		Card card = CloneBattleCard();
		yield return new AddCardsToHandAction(card);
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Zone == CardZone.Hand && !IsCopy)
		{
			React(EnterHandReactor());
		}
	}
}
