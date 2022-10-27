using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class Vulnerable : StatusEffect
{
	[UsedImplicitly]
	public int Value
	{
		get
		{
			GameRunController gameRun = GameRun;
			if (gameRun == null)
			{
				return 50;
			}
			return 50 + ((Owner is PlayerUnit) ? gameRun.PlayerVulnerableExtraPercentage : gameRun.EnemyVulnerableExtraPercentage);
		}
	}

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageReceiving, OnDamageReceiving);
	}

	private void OnDamageReceiving(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		if (damageInfo.DamageType == DamageType.Attack)
		{
			damageInfo.Damage = damageInfo.Amount * (1f + (float)Value / 100f);
			args.DamageInfo = damageInfo;
			args.AddModifier(this);
		}
	}
}
