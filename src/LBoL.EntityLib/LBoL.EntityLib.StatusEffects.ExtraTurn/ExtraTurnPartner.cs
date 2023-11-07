using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.StatusEffects.ExtraTurn;

public abstract class ExtraTurnPartner : StatusEffect
{
	public bool ThisTurnActivating { get; set; }

	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	protected override string GetBaseDescription()
	{
		if (!ThisTurnActivating)
		{
			return ExtraDescription;
		}
		return base.GetBaseDescription();
	}
}
