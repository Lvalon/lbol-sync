using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class CollectionDefense : Card
{
	protected override int AdditionalBlock
	{
		get
		{
			if (Battle == null || IsUpgraded)
			{
				return 0;
			}
			return Battle.DrawZone.Count;
		}
	}

	protected override int AdditionalShield
	{
		get
		{
			if (Battle == null || !IsUpgraded)
			{
				return 0;
			}
			return Battle.DrawZone.Count;
		}
	}
}
