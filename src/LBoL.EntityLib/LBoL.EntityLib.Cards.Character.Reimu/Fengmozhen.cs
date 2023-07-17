using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class Fengmozhen : Card
{
	public bool IsPhantom { get; set; }

	protected override void SetGuns()
	{
		Fengmozhen fengmozhen = this;
		string gunName;
		if (IsPhantom)
		{
			gunName = (IsUpgraded ? "幻影针" : "幻影针B");
		}
		else
		{
			gunName = GunName;
		}
		fengmozhen.CardGuns = new Guns(gunName, 1);
	}
}
