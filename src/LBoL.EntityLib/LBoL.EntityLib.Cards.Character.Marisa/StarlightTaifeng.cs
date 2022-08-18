using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class StarlightTaifeng : Card
{
	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}
}
