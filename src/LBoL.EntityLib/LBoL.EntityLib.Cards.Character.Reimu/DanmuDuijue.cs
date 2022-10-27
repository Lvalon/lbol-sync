using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class DanmuDuijue : Card
{
	protected override int AdditionalBlock
	{
		get
		{
			if (Battle != null && !IsUpgraded)
			{
				return PlayerFirepowerPositive;
			}
			return 0;
		}
	}

	protected override int AdditionalShield
	{
		get
		{
			if (Battle != null && IsUpgraded)
			{
				return PlayerFirepowerPositive;
			}
			return 0;
		}
	}

	protected override int AdditionalValue1
	{
		get
		{
			if (Battle != null)
			{
				return PlayerFirepowerPositive;
			}
			return 0;
		}
	}

	private int PlayerFirepowerPositive => Math.Max(0, Battle.Player.TotalFirepower);

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		yield return BuffAction<Reflect>(Value1);
		if (Battle.Player.HasStatusEffect<Reflect>())
		{
			Battle.Player.GetStatusEffect<Reflect>().Gun = (IsUpgraded ? "弹幕对决B" : "弹幕对决");
		}
	}
}
