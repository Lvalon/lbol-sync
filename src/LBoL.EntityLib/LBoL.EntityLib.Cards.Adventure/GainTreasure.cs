using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Adventure;

[UsedImplicitly]
public sealed class GainTreasure : Card
{
	[UsedImplicitly]
	public int TotalMoney
	{
		get
		{
			if (GameRun == null)
			{
				return 0;
			}
			return GameRun.Stats.TotalGainTreasure;
		}
	}

	protected override string GetBaseDescription()
	{
		if (!((Battle != null) | (TotalMoney != 0)))
		{
			return base.GetBaseDescription();
		}
		return GetExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainMoneyAction(Value1);
	}
}
