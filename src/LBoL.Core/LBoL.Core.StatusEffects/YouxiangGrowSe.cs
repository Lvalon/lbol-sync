using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

public sealed class YouxiangGrowSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		Battle.CardExtraGrowAmount += Level;
	}

	protected override void OnRemoved(Unit unit)
	{
		Battle.CardExtraGrowAmount -= Level;
	}

	public override bool Stack(StatusEffect other)
	{
		Battle.CardExtraGrowAmount += other.Level;
		return base.Stack(other);
	}
}
