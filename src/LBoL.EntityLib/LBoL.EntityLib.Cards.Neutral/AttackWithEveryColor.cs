using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Neutral;

[UsedImplicitly]
public sealed class AttackWithEveryColor : Card
{
	private const string RawGunName = "Shoot";

	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		ManaGroup empty = ManaGroup.Empty;
		foreach (ManaColor singleColor in ManaColors.SingleColors)
		{
			if (pooledMana.GetValue(singleColor) > 0 && XCostRequiredMana.GetValue(singleColor) == 0)
			{
				empty += ManaGroup.Single(singleColor);
			}
		}
		empty.Philosophy = pooledMana.Philosophy;
		int num = 7;
		num -= XCostRequiredMana.SingleColorCount;
		if (GameRun.SynergyAdditionalCount == 1)
		{
			num--;
		}
		else if (GameRun.SynergyAdditionalCount > 1)
		{
			num--;
			Debug.LogWarning(Name + " 还没有处理「每支付」额外加超过1的情况。");
		}
		if (empty.Amount > num)
		{
			empty -= ManaGroup.Philosophies(empty.Amount - num);
		}
		return empty;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<ManaColor> list = ManaColors.SingleColors.Where((ManaColor color) => consumingMana.GetValue(color) > 0).ToList();
		int num = consumingMana.Philosophy + GameRun.SynergyAdditionalCount;
		if (num >= 1)
		{
			for (int num2 = 1; num2 < num; num2++)
			{
				foreach (ManaColor singleColor in ManaColors.SingleColors)
				{
					if (!list.Contains(singleColor))
					{
						list.Add(singleColor);
						break;
					}
				}
			}
			list.Add(ManaColor.Philosophy);
		}
		CardGuns = new Guns();
		foreach (ManaColor item in list)
		{
			CardGuns.Add("Shoot" + item.ToShortName());
		}
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
	}
}
