using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class SanaeMiracle : Card
{
	public override bool Triggered => IsForceCost;

	public override bool IsForceCost
	{
		get
		{
			if (Battle != null)
			{
				return Battle.DrawZone.Count == 0;
			}
			return false;
		}
	}

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}
}
