using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class WindGirl : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		React(new ApplyStatusEffectAction<Graze>(Owner, Level));
		ReactOwnerEvent(Owner.TurnEnding, OnOwnerTurnEnding);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnding(GameEventArgs args)
	{
		int num = Owner.GetStatusEffect<Graze>()?.Level ?? 0;
		if (num < Level)
		{
			yield return new ApplyStatusEffectAction<Graze>(Owner, Level - num);
		}
	}

	public override bool Stack(StatusEffect other)
	{
		bool flag = base.Stack(other);
		if (flag)
		{
			React(new ApplyStatusEffectAction<Graze>(Owner, other.Level));
		}
		return flag;
	}
}
