using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class PhoneBillSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Owner.Dying, (DieEventArgs args) =>
		{
			args.Money += Count;
		});
	}
}
