using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class TuimofuLuanwu : Card
{
	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}
}
