using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class MultiFollower : Card
{
	public override bool ShuffleToBottom => true;

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1, multiGun: false);
	}
}
