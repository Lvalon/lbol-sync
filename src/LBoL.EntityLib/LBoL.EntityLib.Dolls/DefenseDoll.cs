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
	[UsedImplicitly]
	public BlockInfo Block1 => new BlockInfo(Value1, BlockShieldType.Direct);

	[UsedImplicitly]
	public BlockInfo Block2 => new BlockInfo(Value2, BlockShieldType.Direct);

	public override int? DownCounter => CalculateBlock(Block1);

	protected override IEnumerable<BattleAction> PassiveActions()
	{
		NotifyPassiveActivating();
		yield return new CastBlockShieldAction(Owner, Owner, Block1);
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		NotifyActiveActivating();
		yield return new CastBlockShieldAction(Owner, Owner, Block2);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		NotifyActiveActivating();
		yield return new CastBlockShieldAction(Owner, Owner, Block2);
	}
}
