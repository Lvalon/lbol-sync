using System.Collections.Generic;
using LBoL.Core.Battle;

namespace LBoL.Core.Cards;

public abstract class ManaFreezer : Card
{
	private int _freezeTimes;

	public virtual int FreezeLevel => 1;

	public virtual int InitialTimes => 1;

	public int FreezeTimes
	{
		get
		{
			return _freezeTimes;
		}
		set
		{
			_freezeTimes = value;
			NotifyChanged();
		}
	}

	public override bool OnDrawVisual => false;

	public override bool OnDiscardVisual => false;

	public override bool OnExileVisual => false;

	public override bool OnMoveVisual => false;

	public override void Initialize()
	{
		base.Initialize();
		FreezeTimes = InitialTimes;
	}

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

	protected override void OnLeaveBattle()
	{
		Battle.CheckManaFreeze();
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
		FreezeTimes = InitialTimes;
		return null;
	}

	private void EnterHand()
	{
		Battle.CheckManaFreeze();
	}

	private void LeaveHand()
	{
		Battle.CheckManaFreeze();
	}
}
