using JetBrains.Annotations;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class SijiZui : StatusEffect
{
	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	private string ExtraDescription2 => LocalizeProperty("ExtraDescription2", decorated: true);

	protected override string GetBaseDescription()
	{
		int level = Level;
		if (level < 3)
		{
			if (level == 2)
			{
				return ExtraDescription;
			}
			return base.GetBaseDescription();
		}
		return ExtraDescription2;
	}
}
