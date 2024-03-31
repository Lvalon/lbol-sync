using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Normal;

namespace LBoL.EntityLib.StatusEffects.Basic;

public sealed class Drowning : StatusEffect
{
	private bool _isPlayer;

	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	public override string UnitEffectName => "DrowningLoop";

	protected override string GetBaseDescription()
	{
		if (!_isPlayer)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
		if (unit is PlayerUnit)
		{
			_isPlayer = true;
			ReactOwnerEvent(Battle.EnemyDied, OnEnemyDied);
		}
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		if (Owner != null && !Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return DamageAction.Reaction(Owner, Level, (Level >= 15) ? "溺水BuffB" : "溺水BuffA");
		}
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Unit is WaterGirl)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}
}
