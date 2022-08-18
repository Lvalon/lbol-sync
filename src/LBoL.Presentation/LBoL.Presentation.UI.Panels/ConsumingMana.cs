using LBoL.Base;

namespace LBoL.Presentation.UI.Panels;

public class ConsumingMana
{
	public ManaGroup Unpooled { get; }

	public ManaGroup Pooled { get; }

	public ManaGroup TotalMana => Unpooled + Pooled;

	public ConsumingMana(ManaGroup unpooled, ManaGroup pooled)
	{
		Unpooled = unpooled;
		Pooled = pooled;
	}

	public override string ToString()
	{
		return $"{Unpooled}+{Pooled}";
	}
}
