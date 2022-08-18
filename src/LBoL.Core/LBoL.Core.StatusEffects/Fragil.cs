using System;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class Fragil : StatusEffect
{
	[UsedImplicitly]
	public int Value
	{
		get
		{
			GameRunController gameRun = GameRun;
			if (gameRun == null || !(Owner is EnemyUnit))
			{
				return 30;
			}
			return Math.Min(30 + gameRun.FragilExtraPercentage, 100);
		}
	}

	protected override void OnAdded(Unit unit)
	{
		if (unit is PlayerUnit)
		{
			HandleOwnerEvent(unit.BlockShieldGaining, OnBlockGaining);
		}
		else
		{
			Debug.LogError(Name + " added to enemy " + unit.Name + ", which has no effect.");
		}
	}

	private void OnBlockGaining(BlockShieldEventArgs args)
	{
		if (args.Cause == ActionCause.Card || args.Cause == ActionCause.OnlyCalculate)
		{
			float num = 1f - (float)Value / 100f;
			if (args.Type != BlockShieldType.Direct)
			{
				args.Block *= num;
				args.Shield *= num;
			}
		}
	}
}
