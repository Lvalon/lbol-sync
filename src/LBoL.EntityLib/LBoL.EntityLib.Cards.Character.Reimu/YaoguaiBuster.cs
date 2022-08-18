using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class YaoguaiBuster : Card
{
	protected override void SetGuns()
	{
		if (IsUpgraded)
		{
			CardGuns = new Guns(new string[3] { Config.GunNameBurst, Config.GunName, Config.GunNameBurst });
		}
		else
		{
			CardGuns = new Guns(new string[2] { Config.GunName, Config.GunNameBurst });
		}
	}
}
