using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class ZoufangWater : Card
{
	protected override int AdditionalDamage
	{
		get
		{
			if (Battle != null)
			{
				return Battle.BattleCardUsageHistory.Count((Card card) => card.CardType == CardType.Ability) * Value2;
			}
			return 0;
		}
	}

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}
}
