using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Blue;

public sealed class ChillSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		React((LazyActionReactor)DealDamage);
	}

	public override bool Stack(StatusEffect other)
	{
		bool result = base.Stack(other);
		React((LazyActionReactor)DealDamage);
		return result;
	}

	private BattleAction DealDamage()
	{
		return new DamageAction(Owner, Owner, DamageInfo.HpLose(Level), "Chill");
	}
}
