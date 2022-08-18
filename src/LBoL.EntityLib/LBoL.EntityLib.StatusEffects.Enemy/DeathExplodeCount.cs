using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class DeathExplodeCount : DeathExplode
{
	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		Count = Limit;
		HandleOwnerEvent(Owner.TurnEnding, OnTurnEnding);
	}

	private void OnTurnEnding(UnitEventArgs args)
	{
		if (Count > 0)
		{
			int count = Count - 1;
			Count = count;
		}
	}
}
