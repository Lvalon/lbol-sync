using System;
using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class Constrain : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(unit.BlockShieldGaining, OnBlockShieldGaining);
	}

	private IEnumerable<BattleAction> OnBlockShieldGaining(BlockShieldEventArgs args)
	{
		if (args.Cause != ActionCause.OnlyCalculate)
		{
			int num = Math.Min((int)args.Block, Level);
			Level -= num;
			args.Block -= num;
			int num2 = Math.Min((int)args.Shield, Level);
			Level -= num2;
			args.Shield -= num2;
			args.AddModifier(this);
			NotifyActivating();
			if (Level <= 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}
}
