using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.White;

[UsedImplicitly]
public sealed class YukariFlyObjectSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			EnemyUnit unit = Battle.EnemyGroup.Alives.MaxBy((EnemyUnit enemyUnit) => enemyUnit.Hp);
			string gunName = ((Level > 20) ? "超高速B" : "超高速");
			yield return new DamageAction(Owner, unit, DamageInfo.Reaction(Level), gunName);
			yield return new RemoveStatusEffectAction(this);
		}
	}
}
