using System.Linq;
using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class MixAndShake : Card
{
	protected override int AdditionalDamage
	{
		get
		{
			if (Battle != null)
			{
				return Value1 * (Battle.DrawZone.OfType<Potion>().Count() + Battle.DiscardZone.OfType<Potion>().Count());
			}
			return 0;
		}
	}
}
