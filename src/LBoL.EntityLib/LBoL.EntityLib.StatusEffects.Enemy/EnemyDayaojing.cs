using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class EnemyDayaojing : StatusEffect
{
	private bool _skipFirstTurn;

	protected override void OnAdded(Unit unit)
	{
		if (Owner.IsInTurn)
		{
			_skipFirstTurn = true;
		}
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		if (_skipFirstTurn)
		{
			_skipFirstTurn = false;
			yield break;
		}
		Unit owner = Owner;
		if (owner != null && owner.IsAlive)
		{
			NotifyActivating();
			yield return PerformAction.Sfx("FairySupport");
			yield return PerformAction.Effect(Owner, "DaiyoFairy");
			yield return new HealAction(Owner, Owner, Level);
		}
	}
}
