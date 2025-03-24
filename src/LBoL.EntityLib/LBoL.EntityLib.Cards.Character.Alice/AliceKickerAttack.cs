using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Alice;

[UsedImplicitly]
public sealed class AliceKickerAttack : Card
{
	protected override void SetGuns()
	{
		CardGuns = (KickerPlaying ? new Guns(GunName, 2) : new Guns(GunName));
	}
}
