using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class TempSpirit : StatusEffect, IOpposing<TempSpiritNegative>
{
	public OpposeResult Oppose(TempSpiritNegative other)
	{
		if (Level < other.Level)
		{
			other.Level -= Level;
			return OpposeResult.KeepOther;
		}
		if (Level == other.Level)
		{
			return OpposeResult.Neutralize;
		}
		Level -= other.Level;
		return OpposeResult.KeepSelf;
	}

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.TurnEnded, (UnitEventArgs _) =>
		{
			React(new RemoveStatusEffectAction(this));
		});
		HandleOwnerEvent(Owner.BlockShieldGaining, (BlockShieldEventArgs args) =>
		{
			if (args.Type != BlockShieldType.Direct)
			{
				ActionCause cause = args.Cause;
				if (cause == ActionCause.Card || cause == ActionCause.OnlyCalculate || cause == ActionCause.Us)
				{
					if (args.Block != 0f)
					{
						args.Block += Level;
					}
					if (args.Shield != 0f)
					{
						args.Shield += Level;
					}
					args.AddModifier(this);
				}
			}
		});
		HandleOwnerEvent(Owner.BlockShieldCasting, (BlockShieldEventArgs args) =>
		{
			if (args.Type != BlockShieldType.Direct && args.Cause == ActionCause.EnemyAction)
			{
				if (args.Block != 0f)
				{
					args.Block += Level;
				}
				if (args.Shield != 0f)
				{
					args.Shield += Level;
				}
				args.AddModifier(this);
			}
		});
	}
}
