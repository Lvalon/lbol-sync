using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.NoColor;

[UsedImplicitly]
public sealed class RandomShoot : Card
{
	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}
}
