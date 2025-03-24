using JetBrains.Annotations;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class SijiZui : StatusEffect
{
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
