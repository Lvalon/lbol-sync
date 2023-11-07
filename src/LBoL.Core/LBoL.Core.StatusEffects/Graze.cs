using JetBrains.Annotations;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class Graze : StatusEffect
{
	public override string UnitEffectName => "GrazeLoop";

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private void OnOwnerTurnStarted(UnitEventArgs args)
	{
		if ((Owner.HasStatusEffect<WindGirl>() && Level <= Owner.GetStatusEffect<WindGirl>().Level) || (Owner.HasStatusEffect<SuperExtraTurn>() && Owner.GetStatusEffect<SuperExtraTurn>().IsInExtraTurnByThis))
		{
			return;
		}
		if (IsAutoDecreasing)
		{
			int level = Level - 1;
			Level = level;
			if (Level == 0)
			{
				React(new RemoveStatusEffectAction(this));
			}
		}
		else
		{
			IsAutoDecreasing = true;
		}
	}

	public void Activate()
	{
		int level = Level - 1;
		Level = level;
		if (Level > 0)
		{
			NotifyActivating();
		}
		else
		{
			React(new RemoveStatusEffectAction(this));
		}
	}

	public void BeenAccurate()
	{
		int level = Level - 1;
		Level = level;
		if (Level == 0)
		{
			React(new RemoveStatusEffectAction(this));
		}
	}
}
