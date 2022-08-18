using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class DoubleJiejie : Card
{
	private Guns Guns1 => new Guns(Config.GunName);

	private Guns Guns2 => new Guns(new string[2] { Config.GunName, Config.GunNameBurst });

	protected override void SetGuns()
	{
		DoubleJiejie doubleJiejie = this;
		Guns cardGuns;
		if (IsUpgraded)
		{
			cardGuns = ((Battle.Player.Shield > 0 || Battle.Player.Block > 0) ? Guns2 : Guns1);
		}
		else
		{
			cardGuns = ((Battle.Player.Shield > 0) ? Guns2 : Guns1);
		}
		doubleJiejie.CardGuns = cardGuns;
	}
}
