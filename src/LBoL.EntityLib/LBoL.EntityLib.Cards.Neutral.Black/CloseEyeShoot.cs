using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class CloseEyeShoot : Card
{
	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}
}
