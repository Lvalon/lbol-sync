using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class LongLove : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		GameRun.BasicCardIncrease += Level;
	}

	public override bool Stack(StatusEffect other)
	{
		GameRun.BasicCardIncrease += other.Level;
		return base.Stack(other);
	}

	protected override void OnRemoved(Unit unit)
	{
		GameRun.BasicCardIncrease -= Level;
	}
}
