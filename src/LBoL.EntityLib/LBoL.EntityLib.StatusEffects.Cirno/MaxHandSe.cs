using JetBrains.Annotations;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class MaxHandSe : StatusEffect
{
	[UsedImplicitly]
	public int MaxHand => 12;

	protected override void OnAdded(Unit unit)
	{
		Battle.MaxHand = MaxHand;
	}
}
