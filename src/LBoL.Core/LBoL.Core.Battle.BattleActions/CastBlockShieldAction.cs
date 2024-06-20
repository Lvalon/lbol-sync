using System;
using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class CastBlockShieldAction : EventBattleAction<BlockShieldEventArgs>
{
	public bool Cast { get; }

	public CastBlockShieldAction(Unit source, Unit target, int block, int shield, BlockShieldType type = BlockShieldType.Normal, bool cast = true)
	{
		Args = new BlockShieldEventArgs
		{
			Source = source,
			Target = target,
			Block = block,
			Shield = shield,
			Type = type,
			HasBlock = (block > 0),
			HasShield = (shield > 0)
		};
		Cast = cast;
	}

	public CastBlockShieldAction(Unit target, int block, int shield, BlockShieldType type = BlockShieldType.Normal, bool cast = true)
		: this(target, target, block, shield, type, cast)
	{
	}

	public CastBlockShieldAction(Unit source, Unit target, BlockInfo block, bool cast = true)
		: this(source, target, block.Block, 0, block.Type, cast)
	{
	}

	public CastBlockShieldAction(Unit target, BlockInfo block, bool cast = true)
		: this(target, target, block.Block, 0, block.Type, cast)
	{
	}

	public CastBlockShieldAction(Unit source, Unit target, ShieldInfo shield, bool cast = true)
		: this(source, target, 0, shield.Shield, shield.Type, cast)
	{
	}

	public CastBlockShieldAction(Unit target, ShieldInfo shield, bool cast = true)
		: this(target, target, 0, shield.Shield, shield.Type, cast)
	{
	}

	public CastBlockShieldAction(Unit source, Unit target, BlockInfo block, ShieldInfo shield, bool cast = true)
		: this(source, target, block.Block, shield.Shield, block.Type, cast)
	{
		if (shield.Type != block.Type)
		{
			throw new ArgumentException($"Block({block.Type}) and Shield({shield.Type}) has different type");
		}
	}

	public CastBlockShieldAction(Unit target, BlockInfo block, ShieldInfo shield, bool cast = true)
		: this(target, target, block.Block, shield.Shield, block.Type, cast)
	{
		if (shield.Type != block.Type)
		{
			throw new ArgumentException($"Block({block.Type}) and Shield({shield.Type}) has different type");
		}
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		if (Args.Target.IsInvalidTarget)
		{
			Args.ForceCancelBecause(CancelCause.InvalidTarget);
			yield break;
		}
		yield return CreateEventPhase("BlockShieldCasting", Args, Args.Source?.BlockShieldCasting);
		yield return CreateEventPhase("BlockShieldGaining", Args, Args.Target.BlockShieldGaining);
		yield return CreatePhase("Main", () =>
		{
			var (num, num2) = Battle.CastBlockShield(Args.Target, Args.Block, Args.Shield);
			if (!Args.Block.Approximately(num) || Args.Shield.Approximately(num2))
			{
				BlockShieldEventArgs args = Args;
				BlockShieldEventArgs args2 = Args;
				float num3 = num;
				float num4 = num2;
				float num5 = (args.Block = num3);
				num5 = (args2.Shield = num4);
				Args.IsModified = true;
			}
		}, hasViewer: true);
		yield return CreateEventPhase("BlockShieldCasted", Args, Args.Source?.BlockShieldCasted);
		yield return CreateEventPhase("BlockShieldGained", Args, Args.Target.BlockShieldGained);
	}
}
