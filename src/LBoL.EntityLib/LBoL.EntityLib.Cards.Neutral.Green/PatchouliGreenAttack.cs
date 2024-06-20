using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class PatchouliGreenAttack : Card
{
	public override bool Triggered => CanUse;

	public override bool CanUse
	{
		get
		{
			if (Battle != null)
			{
				return Battle.BattleMana.Amount >= Value1;
			}
			return false;
		}
	}
}
