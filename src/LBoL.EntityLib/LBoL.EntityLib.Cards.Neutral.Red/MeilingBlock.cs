using System;
using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class MeilingBlock : Card
{
	protected override int AdditionalBlock
	{
		get
		{
			if (Battle != null)
			{
				return PlayerFirepowerPositive;
			}
			return 0;
		}
	}

	protected override int AdditionalShield
	{
		get
		{
			if (Battle != null)
			{
				return PlayerFirepowerPositive;
			}
			return 0;
		}
	}

	private int PlayerFirepowerPositive => Math.Max(0, Battle.Player.TotalFirepower);
}
