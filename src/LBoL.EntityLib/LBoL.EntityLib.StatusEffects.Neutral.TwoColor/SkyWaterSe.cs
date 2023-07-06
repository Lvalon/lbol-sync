using JetBrains.Annotations;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class SkyWaterSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		Battle.DrawCardCount += Level;
	}

	public override bool Stack(StatusEffect other)
	{
		Battle.DrawCardCount += other.Level;
		return base.Stack(other);
	}

	protected override void OnRemoved(Unit unit)
	{
		Battle.DrawCardCount -= Level;
	}
}
