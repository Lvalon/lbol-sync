using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class RinSummon : StatusEffect
{
	private const int MaxLevel = 3;

	protected override void OnAdded(Unit unit)
	{
		Count = Limit;
		HandleOwnerEvent(Owner.TurnEnding, OnOwnerTurnEnding);
	}

	private void OnOwnerTurnEnding(UnitEventArgs args)
	{
		if (Count > 0)
		{
			int count = Count - 1;
			Count = count;
			NotifyChanged();
		}
		if (Count <= 0 && Level < 3)
		{
			int count = Level + 1;
			Level = count;
			Count = Limit;
			NotifyActivating();
		}
	}
}
