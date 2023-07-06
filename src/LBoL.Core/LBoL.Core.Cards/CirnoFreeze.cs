using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core.Battle;

namespace LBoL.Core.Cards;

[UsedImplicitly]
public sealed class CirnoFreeze : Card
{
	public override bool OnDrawVisual => false;

	public override bool OnDiscardVisual => false;

	public override bool OnExileVisual => false;

	public override bool OnMoveVisual => false;

	public override IEnumerable<BattleAction> OnDraw()
	{
		EnterHand();
		return null;
	}

	public override IEnumerable<BattleAction> OnMove(CardZone srcZone, CardZone dstZone)
	{
		if (srcZone == CardZone.Hand)
		{
			LeaveHand();
		}
		if (dstZone == CardZone.Hand)
		{
			EnterHand();
		}
		return null;
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Zone == CardZone.Hand)
		{
			EnterHand();
		}
	}

	public override IEnumerable<BattleAction> OnDiscard(CardZone srcZone)
	{
		if (srcZone == CardZone.Hand)
		{
			LeaveHand();
		}
		return null;
	}

	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (srcZone == CardZone.Hand)
		{
			LeaveHand();
		}
		return null;
	}

	private void EnterHand()
	{
		Battle.CirnoFreezing = true;
	}

	private void LeaveHand()
	{
		if (Battle.HandZone.Count((Card card) => card != this && card is CirnoFreeze) == 0)
		{
			Battle.CirnoFreezing = false;
		}
	}
}
