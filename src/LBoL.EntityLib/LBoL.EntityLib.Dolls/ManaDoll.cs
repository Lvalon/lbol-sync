using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Dolls;

[UsedImplicitly]
public sealed class ManaDoll : Doll
{
	[UsedImplicitly]
	public ManaGroup Mana1 => ManaGroup.Philosophies(1);

	[UsedImplicitly]
	public ManaGroup Mana2 => ManaGroup.Philosophies(2);

	protected override IEnumerable<BattleAction> PassiveActions()
	{
		NotifyPassiveActivating();
		yield return new GainManaAction(Mana1);
	}

	protected override IEnumerable<BattleAction> ActiveActions()
	{
		NotifyActiveActivating();
		yield return new GainManaAction(Mana2);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		NotifyActiveActivating();
		yield return new GainManaAction(Mana2);
	}
}
