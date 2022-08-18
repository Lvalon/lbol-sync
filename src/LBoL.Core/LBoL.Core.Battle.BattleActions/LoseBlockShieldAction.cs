using LBoL.Base.Extensions;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class LoseBlockShieldAction : SimpleEventBattleAction<BlockShieldEventArgs>
{
	public LoseBlockShieldAction(Unit target, int block, int shield, bool forced = false)
	{
		Args = new BlockShieldEventArgs
		{
			Target = target,
			Block = block,
			Shield = shield,
			CanCancel = !forced
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Args.Target.BlockShieldLosing);
	}

	protected override void MainPhase()
	{
		var (num, num2) = Battle.LoseBlockShield(Args.Target, Args.Block, Args.Shield);
		if (!Args.Block.Approximately(num) || !Args.Shield.Approximately(num2))
		{
			BlockShieldEventArgs args = Args;
			BlockShieldEventArgs args2 = Args;
			float num3 = num;
			float num4 = num2;
			float num5 = (args.Block = num3);
			num5 = (args2.Shield = num4);
			Args.IsModified = true;
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Args.Target.BlockShieldLost);
	}
}
