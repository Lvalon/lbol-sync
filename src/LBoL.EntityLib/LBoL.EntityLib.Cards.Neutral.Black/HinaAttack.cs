using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class HinaAttack : Card
{
	protected override int AdditionalValue1
	{
		get
		{
			if (GameRun != null)
			{
				return GameRun.BaseDeck.Count((Card card) => card.CardType == CardType.Misfortune);
			}
			return 0;
		}
	}

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}
}
