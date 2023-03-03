using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class PisiSkillSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnEnded, OnTurnEnded);
		ReactOwnerEvent(Battle.Player.BlockShieldGaining, OnBlockShieldGaining);
	}

	private IEnumerable<BattleAction> OnBlockShieldGaining(BlockShieldEventArgs args)
	{
		float block = args.Block;
		args.Block = 0f;
		yield return new DamageAction(Battle.Player, Battle.RandomAliveEnemy, DamageInfo.Reaction((float)Level * block));
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
