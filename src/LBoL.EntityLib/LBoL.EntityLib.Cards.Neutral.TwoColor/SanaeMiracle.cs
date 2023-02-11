using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class SanaeMiracle : Card
{
	public override bool Triggered => CanUse;

	public override bool CanUse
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

	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (Battle != null && !CanUse)
		{
			return ExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}
}
