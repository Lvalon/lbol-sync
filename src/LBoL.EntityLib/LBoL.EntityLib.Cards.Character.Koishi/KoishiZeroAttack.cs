using JetBrains.Annotations;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiZeroAttack : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.Player.HasStatusEffect<MoodEnlight>();
			}
			return false;
		}
	}

	private Guns Guns1 => new Guns(Config.GunName);

	private Guns Guns2 => new Guns(new string[2] { Config.GunName, Config.GunNameBurst });

	protected override void SetGuns()
	{
		CardGuns = (PlayInTriggered ? Guns2 : Guns1);
	}
}
