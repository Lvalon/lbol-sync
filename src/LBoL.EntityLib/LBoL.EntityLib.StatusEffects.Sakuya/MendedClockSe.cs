using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class MendedClockSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarting, OnTurnStarting);
	}

	private IEnumerable<BattleAction> OnTurnStarting(UnitEventArgs args)
	{
		if (Battle.Player.Hp < Level)
		{
			yield return new HealAction(Owner, Owner, Level - Battle.Player.Hp);
		}
		if (Battle.Player.Hp > Level)
		{
			yield return new DamageAction(Owner, Owner, DamageInfo.HpLose(Battle.Player.Hp - Level));
		}
		if (Battle.Player.Hp == Level)
		{
			yield return null;
		}
		yield return new RemoveStatusEffectAction(this);
	}
}
