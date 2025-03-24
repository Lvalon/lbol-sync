using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.StatusEffects.ExtraTurn;

public abstract class ExtraTurnPartner : StatusEffect
{
	protected bool ThisTurnActivating { get; set; }

	protected override string GetBaseDescription()
	{
		if (!ThisTurnActivating)
		{
			return ExtraDescription;
		}
		return base.GetBaseDescription();
	}
}
