using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class BoliDajiejieSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Owner.BlockShieldGaining, OnOwnerBlockShieldGaining);
		React((LazySequencedReactor)BlockToShield);
	}

	private IEnumerable<BattleAction> BlockToShield()
	{
		int block = Owner.Block;
		if (block > 0)
		{
			yield return new LoseBlockShieldAction(Owner, block, 0);
			yield return new CastBlockShieldAction(Owner, 0, block, BlockShieldType.Direct, cast: false);
		}
	}

	private void OnOwnerBlockShieldGaining(BlockShieldEventArgs args)
	{
		if (args.Block != 0f && args.Cause != ActionCause.OnlyCalculate)
		{
			args.Shield += args.Block;
			args.Block = 0f;
			args.AddModifier(this);
			NotifyActivating();
		}
	}
}
