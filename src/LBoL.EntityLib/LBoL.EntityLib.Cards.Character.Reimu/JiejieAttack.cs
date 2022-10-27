using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class JiejieAttack : Card
{
	private string Gun1
	{
		get
		{
			if (!IsUpgraded)
			{
				return "结界猛击";
			}
			return "结界猛击B";
		}
	}

	private string Gun2
	{
		get
		{
			if (!IsUpgraded)
			{
				return "结界猛击2";
			}
			return "结界猛击2B";
		}
	}

	[UsedImplicitly]
	public int ShieldDamage
	{
		get
		{
			if (Battle != null)
			{
				return Battle.Player.Shield;
			}
			return 0;
		}
	}

	protected override int AdditionalDamage => ShieldDamage;

	protected override void SetGuns()
	{
		CardGuns = ((ShieldDamage > 0) ? new Guns(Gun2) : new Guns(Gun1));
	}
}
