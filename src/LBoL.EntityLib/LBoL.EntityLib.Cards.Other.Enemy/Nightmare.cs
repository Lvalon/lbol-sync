using System.Linq;
using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Enemy;

[UsedImplicitly]
public sealed class Nightmare : Card
{
	[UsedImplicitly]
	public int NightmareCount
	{
		get
		{
			if (Battle != null)
			{
				return Battle.EnumerateAllCardsButExile().Count((Card card) => card is Nightmare);
			}
			return 0;
		}
	}
}
