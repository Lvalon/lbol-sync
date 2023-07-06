using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Red;

public sealed class MeihongPowerSe : StatusEffect
{
	[UsedImplicitly]
	public int Heal => Level * 2;

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarting, OnOwnerTurnStarting);
		ReactOwnerEvent(Battle.BattleEnding, OnBattleEnding);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarting(UnitEventArgs args)
	{
		NotifyActivating();
		yield return new ApplyStatusEffectAction<Firepower>(Owner, Level);
	}

	private IEnumerable<BattleAction> OnBattleEnding(GameEventArgs args)
	{
		if (Battle.Player.IsAlive && Battle.Player.Hp <= (Battle.Player.MaxHp + 1) / 2)
		{
			NotifyActivating();
			yield return new HealAction(Battle.Player, Battle.Player, Heal);
		}
	}
}
