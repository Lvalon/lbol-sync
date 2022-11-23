using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Dolls;

[UsedImplicitly]
public sealed class DefenseDoll : Doll
{
	public BlockInfo Block1 => new BlockInfo(Value1 + OwnerDollLevel);

	public BlockInfo Block2 => new BlockInfo(Value2 + OwnerDollLevel);

	public override int? DownCounter => Value1 + OwnerDollLevel;

	protected override IEnumerable<BattleAction> PassiveActions()
	{
		yield return new CastBlockShieldAction(Owner, Owner, Block1, BlockShieldType.Direct);
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		yield return new CastBlockShieldAction(Owner, Owner, Block2, BlockShieldType.Direct);
	}
}
