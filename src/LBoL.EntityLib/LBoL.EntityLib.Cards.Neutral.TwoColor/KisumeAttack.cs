using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class KisumeAttack : Card
{
	protected override int AdditionalDamage
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return Battle.DrawZone.Count;
		}
	}
}
