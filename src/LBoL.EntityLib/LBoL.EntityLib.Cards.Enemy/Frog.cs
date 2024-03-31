using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Enemy;

public sealed class Frog : Card
{
	[UsedImplicitly]
	public string CardName
	{
		get
		{
			if (OriginalCard == null)
			{
				return "Game.UnknownCard".Localize();
			}
			return OriginalCard.Name;
		}
	}

	public Card OriginalCard { get; set; }
}
